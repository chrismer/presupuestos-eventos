using Npgsql;
using NpgsqlTypes;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

/// <summary>
/// Presupuestos en PostgreSQL. El evento vive en la fila de presupuesto; los ítems en presupuesto_item
/// (una sola tabla con columna tipo) y los especiales de cada ítem de menú en menu_especial_solicitado.
/// Arma los presupuestos con los MISMOS objetos de los repositorios de cliente, salón y menús.
/// </summary>
public sealed class PresupuestoPgRepository : PgRepository<Presupuesto>
{
    // Valores de la columna presupuesto_item.tipo (ver docs/schema.sql).
    private const string TipoLugar = "Lugar";
    private const string TipoMenu = "Menu";
    private const string TipoServicio = "Servicio";

    private readonly IRepository<Cliente> clienteRepo;
    private readonly IRepository<Salon> salonRepo;
    private readonly IRepository<TipoMenuBase> menuBaseRepo;
    private readonly IRepository<TipoMenuEspecial> menuEspecialRepo;

    public PresupuestoPgRepository(
        ConexionDb conexion,
        IRepository<Cliente> clienteRepo,
        IRepository<Salon> salonRepo,
        IRepository<TipoMenuBase> menuBaseRepo,
        IRepository<TipoMenuEspecial> menuEspecialRepo)
        : base(conexion)
    {
        ArgumentNullException.ThrowIfNull(clienteRepo);
        ArgumentNullException.ThrowIfNull(salonRepo);
        ArgumentNullException.ThrowIfNull(menuBaseRepo);
        ArgumentNullException.ThrowIfNull(menuEspecialRepo);

        this.clienteRepo = clienteRepo;
        this.salonRepo = salonRepo;
        this.menuBaseRepo = menuBaseRepo;
        this.menuEspecialRepo = menuEspecialRepo;
    }

    // ---------------------------------------------------------------- lectura

    /// <summary>
    /// Lee especiales, ítems y presupuestos (en ese orden, porque cada nivel necesita el anterior),
    /// con una sola conexión. Ítems y especiales ordenados por id.
    /// </summary>
    protected override List<Presupuesto> LeerTodas()
    {
        using NpgsqlConnection con = conexion.Abrir();

        Dictionary<int, List<MenuEspecialSolicitado>> especialesPorItem = LeerEspeciales(con);
        Dictionary<int, List<IFacturable>> itemsPorPresupuesto = LeerItems(con, especialesPorItem);
        return LeerPresupuestos(con, itemsPorPresupuesto);
    }

    private Dictionary<int, List<MenuEspecialSolicitado>> LeerEspeciales(NpgsqlConnection con)
    {
        Dictionary<int, List<MenuEspecialSolicitado>> resultado = new Dictionary<int, List<MenuEspecialSolicitado>>();

        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT item_id, tipo_menu_especial_id, tipo_invitado, cantidad, precio_unitario " +
            "FROM menu_especial_solicitado ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            int itemId = lector.GetInt32(0);
            int tipoId = lector.GetInt32(1);

            TipoMenuEspecial tipo = menuEspecialRepo.ObtenerPorId(tipoId)
                ?? throw new InvalidOperationException("Datos rotos: un menú especial guardado no existe en el catálogo.");

            MenuEspecialSolicitado pedido = MenuEspecialSolicitado.Reconstruir(
                tipo,
                LeerTipoInvitado(lector.GetString(2)),
                lector.GetInt32(3),
                lector.GetDecimal(4));

            if (!resultado.TryGetValue(itemId, out List<MenuEspecialSolicitado>? lista))
            {
                lista = new List<MenuEspecialSolicitado>();
                resultado.Add(itemId, lista);
            }

            lista.Add(pedido);
        }

        return resultado;
    }

    private Dictionary<int, List<IFacturable>> LeerItems(
        NpgsqlConnection con,
        Dictionary<int, List<MenuEspecialSolicitado>> especialesPorItem)
    {
        Dictionary<int, List<IFacturable>> resultado = new Dictionary<int, List<IFacturable>>();

        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, presupuesto_id, tipo, titulo, detalle, costo_fijo, menu_base_id, precio_adulto, precio_nino " +
            "FROM presupuesto_item ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            int itemId = lector.GetInt32(0);
            int presupuestoId = lector.GetInt32(1);
            IFacturable item = MapearItem(lector, itemId, especialesPorItem);

            if (!resultado.TryGetValue(presupuestoId, out List<IFacturable>? lista))
            {
                lista = new List<IFacturable>();
                resultado.Add(presupuestoId, lista);
            }

            lista.Add(item);
        }

        return resultado;
    }

    /// <summary>
    /// Frontera entre tablas y objetos: según la columna tipo se reconstruye la subclase que corresponde.
    /// Este es el único lugar del sistema que distingue Lugar, Menu y Servicio por texto.
    /// </summary>
    private IFacturable MapearItem(
        NpgsqlDataReader lector,
        int itemId,
        Dictionary<int, List<MenuEspecialSolicitado>> especialesPorItem)
    {
        string tipo = lector.GetString(2);
        string titulo = lector.GetString(3);
        string? detalle = LeerTextoONulo(lector, 4);
        decimal? costoFijo = LeerDecimalONulo(lector, 5);

        switch (tipo)
        {
            case TipoLugar:
                return new ItemLugar(titulo, ExigirTexto(detalle), ExigirDecimal(costoFijo));

            case TipoServicio:
                return new ItemServicioAdicional(titulo, ExigirTexto(detalle), ExigirDecimal(costoFijo));

            case TipoMenu:
                int menuBaseId = LeerEnteroONulo(lector, 6)
                    ?? throw new InvalidOperationException("Datos rotos: un ítem de menú no tiene menú base.");
                TipoMenuBase menuBase = menuBaseRepo.ObtenerPorId(menuBaseId)
                    ?? throw new InvalidOperationException("Datos rotos: un menú base guardado no existe en el catálogo.");

                List<MenuEspecialSolicitado> especiales = especialesPorItem.TryGetValue(
                    itemId, out List<MenuEspecialSolicitado>? encontrados)
                    ? encontrados
                    : new List<MenuEspecialSolicitado>();

                return ItemMenu.Reconstruir(
                    titulo,
                    menuBase,
                    ExigirDecimal(LeerDecimalONulo(lector, 7)),
                    ExigirDecimal(LeerDecimalONulo(lector, 8)),
                    especiales);

            default:
                throw new InvalidOperationException("Datos rotos: tipo de ítem desconocido.");
        }
    }

    private List<Presupuesto> LeerPresupuestos(
        NpgsqlConnection con,
        Dictionary<int, List<IFacturable>> itemsPorPresupuesto)
    {
        List<Presupuesto> presupuestos = new List<Presupuesto>();

        using NpgsqlCommand comando = new NpgsqlCommand(
            "SELECT id, numero, fecha_confeccion, estado, cliente_id, salon_id, fecha_evento, hora_inicio, " +
            "duracion_horas, cantidad_adultos, cantidad_ninos, ruta_pdf FROM presupuesto ORDER BY id", con);
        using NpgsqlDataReader lector = comando.ExecuteReader();

        while (lector.Read())
        {
            int id = lector.GetInt32(0);

            Cliente cliente = clienteRepo.ObtenerPorId(lector.GetInt32(4))
                ?? throw new InvalidOperationException("Datos rotos: el cliente de un presupuesto no existe.");
            Salon salon = salonRepo.ObtenerPorId(lector.GetInt32(5))
                ?? throw new InvalidOperationException("Datos rotos: el salón de un presupuesto no existe.");

            DateOnly fechaEvento = lector.GetFieldValue<DateOnly>(6);
            Evento evento = new Evento(
                fechaEvento.ToDateTime(TimeOnly.MinValue),
                lector.GetFieldValue<TimeOnly>(7),
                lector.GetInt32(8),
                lector.GetInt32(9),
                lector.GetInt32(10),
                salon);

            List<IFacturable> items = itemsPorPresupuesto.TryGetValue(id, out List<IFacturable>? encontrados)
                ? encontrados
                : new List<IFacturable>();

            // timestamp sin zona: Npgsql lo devuelve con Kind Unspecified; no se convierte de zona.
            DateTime fechaConfeccion = lector.GetDateTime(2);

            presupuestos.Add(Presupuesto.Reconstruir(
                id,
                lector.GetString(1),
                fechaConfeccion,
                LeerEstado(lector.GetString(3)),
                LeerTextoONulo(lector, 11),
                cliente,
                evento,
                items));
        }

        return presupuestos;
    }

    // ---------------------------------------------------------------- escritura

    /// <summary>
    /// Inserta el presupuesto, sus ítems y los especiales de cada ítem de menú en UNA transacción,
    /// con una sola conexión. Si algo falla, rollback. Devuelve el id sólo después del commit, así
    /// AsignarId y el alta en la caché (en la clase base) sólo ocurren si todo se guardó.
    /// </summary>
    protected override int Insertar(Presupuesto p)
    {
        if (p.Cliente == null || p.Cliente.Id == 0)
        {
            throw new InvalidOperationException("El cliente del presupuesto tiene que estar guardado antes.");
        }

        if (p.Evento.Salon.Id == 0)
        {
            throw new InvalidOperationException("El salón del presupuesto no tiene id.");
        }

        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlTransaction transaccion = con.BeginTransaction();

        try
        {
            int presupuestoId = InsertarPresupuesto(con, transaccion, p);

            foreach (IFacturable item in p.ObtenerItems())
            {
                InsertarItem(con, transaccion, presupuestoId, item);
            }

            transaccion.Commit();
            return presupuestoId;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Después de guardado sólo cambian el estado y la ruta del PDF. Los ítems nunca cambian, no se tocan.
    /// </summary>
    protected override void ActualizarFila(Presupuesto p)
    {
        using NpgsqlConnection con = conexion.Abrir();
        using NpgsqlCommand comando = new NpgsqlCommand(
            "UPDATE presupuesto SET estado = @estado, ruta_pdf = @ruta_pdf WHERE id = @id", con);
        comando.Parameters.AddWithValue("estado", p.Estado.ToString());
        comando.Parameters.AddWithValue("ruta_pdf", NpgsqlDbType.Varchar, ValorONulo(p.RutaPdf));
        comando.Parameters.AddWithValue("id", p.Id);

        comando.ExecuteNonQuery();
    }

    private static int InsertarPresupuesto(NpgsqlConnection con, NpgsqlTransaction transaccion, Presupuesto p)
    {
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO presupuesto (numero, fecha_confeccion, estado, cliente_id, salon_id, fecha_evento, " +
            "hora_inicio, duracion_horas, cantidad_adultos, cantidad_ninos, ruta_pdf) " +
            "VALUES (@numero, @fecha_confeccion, @estado, @cliente_id, @salon_id, @fecha_evento, " +
            "@hora_inicio, @duracion_horas, @cantidad_adultos, @cantidad_ninos, @ruta_pdf) RETURNING id",
            con,
            transaccion);

        // timestamp sin zona: misma hora, sin conversión, marcada como Unspecified.
        DateTime fechaConfeccion = DateTime.SpecifyKind(p.FechaConfeccion, DateTimeKind.Unspecified);

        comando.Parameters.AddWithValue("numero", p.NumeroPresupuesto);
        comando.Parameters.AddWithValue("fecha_confeccion", NpgsqlDbType.Timestamp, fechaConfeccion);
        comando.Parameters.AddWithValue("estado", p.Estado.ToString());
        comando.Parameters.AddWithValue("cliente_id", p.Cliente!.Id);
        comando.Parameters.AddWithValue("salon_id", p.Evento.Salon.Id);
        comando.Parameters.AddWithValue("fecha_evento", NpgsqlDbType.Date, DateOnly.FromDateTime(p.Evento.FechaEvento));
        comando.Parameters.AddWithValue("hora_inicio", NpgsqlDbType.Time, p.Evento.HoraInicio);
        comando.Parameters.AddWithValue("duracion_horas", p.Evento.DuracionHoras);
        comando.Parameters.AddWithValue("cantidad_adultos", p.Evento.CantidadAdultos);
        comando.Parameters.AddWithValue("cantidad_ninos", p.Evento.CantidadNinos);
        comando.Parameters.AddWithValue("ruta_pdf", NpgsqlDbType.Varchar, ValorONulo(p.RutaPdf));

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    /// <summary>
    /// Frontera entre objetos y tablas: para guardar un ítem hay que saber qué subclase es, y ese
    /// switch vive sólo acá. El resto del sistema usa los ítems por la interfaz IFacturable.
    /// Los ítems no reciben id (decisión 32): el id devuelto sólo se usa como item_id de los especiales.
    /// </summary>
    private static void InsertarItem(NpgsqlConnection con, NpgsqlTransaction transaccion, int presupuestoId, IFacturable item)
    {
        switch (item)
        {
            case ItemLugar lugar:
                InsertarFilaItem(con, transaccion, presupuestoId, TipoLugar, lugar.TituloItem,
                    lugar.NombreSalon, lugar.CostoItem, null, null, null);
                break;

            case ItemServicioAdicional servicio:
                InsertarFilaItem(con, transaccion, presupuestoId, TipoServicio, servicio.TituloItem,
                    servicio.DetalleServicio, servicio.CostoItem, null, null, null);
                break;

            case ItemMenu menu:
                int itemId = InsertarFilaItem(con, transaccion, presupuestoId, TipoMenu, menu.TituloItem,
                    null, null, menu.MenuBase.Id, menu.PrecioAdulto, menu.PrecioNino);

                foreach (MenuEspecialSolicitado especial in menu.MenusEspeciales)
                {
                    InsertarEspecial(con, transaccion, itemId, especial);
                }

                break;

            default:
                throw new InvalidOperationException("Tipo de ítem sin mapeo a la base: " + item.GetType().Name + ".");
        }
    }

    private static int InsertarFilaItem(
        NpgsqlConnection con,
        NpgsqlTransaction transaccion,
        int presupuestoId,
        string tipo,
        string titulo,
        string? detalle,
        decimal? costoFijo,
        int? menuBaseId,
        decimal? precioAdulto,
        decimal? precioNino)
    {
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO presupuesto_item (presupuesto_id, tipo, titulo, detalle, costo_fijo, menu_base_id, " +
            "precio_adulto, precio_nino) VALUES (@presupuesto_id, @tipo, @titulo, @detalle, @costo_fijo, " +
            "@menu_base_id, @precio_adulto, @precio_nino) RETURNING id",
            con,
            transaccion);

        comando.Parameters.AddWithValue("presupuesto_id", presupuestoId);
        comando.Parameters.AddWithValue("tipo", tipo);
        comando.Parameters.AddWithValue("titulo", titulo);
        comando.Parameters.AddWithValue("detalle", NpgsqlDbType.Varchar, ValorONulo(detalle));
        comando.Parameters.AddWithValue("costo_fijo", NpgsqlDbType.Numeric, ValorONulo(costoFijo));
        comando.Parameters.AddWithValue("menu_base_id", NpgsqlDbType.Integer, ValorONulo(menuBaseId));
        comando.Parameters.AddWithValue("precio_adulto", NpgsqlDbType.Numeric, ValorONulo(precioAdulto));
        comando.Parameters.AddWithValue("precio_nino", NpgsqlDbType.Numeric, ValorONulo(precioNino));

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    private static void InsertarEspecial(
        NpgsqlConnection con,
        NpgsqlTransaction transaccion,
        int itemId,
        MenuEspecialSolicitado especial)
    {
        using NpgsqlCommand comando = new NpgsqlCommand(
            "INSERT INTO menu_especial_solicitado (item_id, tipo_menu_especial_id, tipo_invitado, cantidad, " +
            "precio_unitario) VALUES (@item_id, @tipo_menu_especial_id, @tipo_invitado, @cantidad, @precio_unitario)",
            con,
            transaccion);

        comando.Parameters.AddWithValue("item_id", itemId);
        comando.Parameters.AddWithValue("tipo_menu_especial_id", especial.Tipo.Id);
        comando.Parameters.AddWithValue("tipo_invitado", especial.TipoInvitado.ToString());
        comando.Parameters.AddWithValue("cantidad", especial.Cantidad);
        comando.Parameters.AddWithValue("precio_unitario", especial.PrecioUnitario);

        comando.ExecuteNonQuery();
    }

    // ---------------------------------------------------------------- conversiones

    private static EstadoPresupuesto LeerEstado(string texto)
    {
        if (!Enum.TryParse(texto, out EstadoPresupuesto estado) || !Enum.IsDefined(estado))
        {
            throw new InvalidOperationException("Datos rotos: estado de presupuesto desconocido.");
        }

        return estado;
    }

    private static TipoInvitado LeerTipoInvitado(string texto)
    {
        if (!Enum.TryParse(texto, out TipoInvitado tipo) || !Enum.IsDefined(tipo))
        {
            throw new InvalidOperationException("Datos rotos: tipo de invitado desconocido.");
        }

        return tipo;
    }

    private static string ExigirTexto(string? valor)
    {
        return valor ?? throw new InvalidOperationException("Datos rotos: falta un texto obligatorio del ítem.");
    }

    private static decimal ExigirDecimal(decimal? valor)
    {
        return valor ?? throw new InvalidOperationException("Datos rotos: falta un monto obligatorio del ítem.");
    }
}
