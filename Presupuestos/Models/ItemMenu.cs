using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>
/// Catering del evento: un menú base más los menús especiales pedidos. Los especiales se
/// descuentan del menú base por tipo de invitado: con 100 adultos y 5 adultos vegetarianos,
/// el menú base se cobra a 95 adultos.
/// </summary>
public class ItemMenu : ItemFacturable
{
    private readonly List<MenuEspecialSolicitado> menusEspeciales;

    /// <summary>Referencia al catálogo, sólo para el nombre.</summary>
    public TipoMenuBase MenuBase { get; private set; }

    /// <summary>Precio por adulto copiado del menú base al crear el ítem.</summary>
    public decimal PrecioAdulto { get; private set; }

    /// <summary>Precio por niño copiado del menú base al crear el ítem.</summary>
    public decimal PrecioNino { get; private set; }

    public IReadOnlyList<MenuEspecialSolicitado> MenusEspeciales
    {
        get { return menusEspeciales.AsReadOnly(); }
    }

    public ItemMenu(string tituloItem, TipoMenuBase menuBase)
        : base(tituloItem)
    {
        ArgumentNullException.ThrowIfNull(menuBase);

        MenuBase = menuBase;
        PrecioAdulto = menuBase.CostoPara(TipoInvitado.Adulto);
        PrecioNino = menuBase.CostoPara(TipoInvitado.Nino);
        menusEspeciales = new List<MenuEspecialSolicitado>();
    }

    /// <summary>
    /// Reconstruye un ítem de menú ya guardado, con los precios pactados en su momento (no los del catálogo
    /// actual). Los especiales se cargan directo, sin AgregarMenuEspecial, que juntaría duplicados.
    /// </summary>
    public static ItemMenu Reconstruir(
        string tituloItem,
        TipoMenuBase menuBase,
        decimal precioAdulto,
        decimal precioNino,
        IEnumerable<MenuEspecialSolicitado> menusEspeciales)
    {
        ArgumentNullException.ThrowIfNull(menusEspeciales);

        if (precioAdulto <= 0)
        {
            throw new NegocioException("El precio por adulto del menú debe ser mayor a cero.");
        }

        if (precioNino <= 0)
        {
            throw new NegocioException("El precio por niño del menú debe ser mayor a cero.");
        }

        // El constructor valida título y menú base, y copia los precios actuales: se reemplazan por los pactados.
        ItemMenu item = new ItemMenu(tituloItem, menuBase);
        item.PrecioAdulto = precioAdulto;
        item.PrecioNino = precioNino;

        foreach (MenuEspecialSolicitado m in menusEspeciales)
        {
            ArgumentNullException.ThrowIfNull(m);
            item.menusEspeciales.Add(m);
        }

        return item;
    }

    /// <summary>
    /// Si ya hay un pedido del mismo menú especial para el mismo tipo de invitado, le suma la
    /// cantidad (conserva el precio que ya tenía); si no, lo agrega.
    /// </summary>
    public void AgregarMenuEspecial(MenuEspecialSolicitado m)
    {
        ArgumentNullException.ThrowIfNull(m);

        foreach (MenuEspecialSolicitado existente in menusEspeciales)
        {
            if (existente.Tipo.Id == m.Tipo.Id && existente.TipoInvitado == m.TipoInvitado)
            {
                existente.SumarCantidad(m.Cantidad);
                return;
            }
        }

        menusEspeciales.Add(m);
    }

    public void QuitarMenuEspecial(MenuEspecialSolicitado m)
    {
        ArgumentNullException.ThrowIfNull(m);

        if (!menusEspeciales.Remove(m))
        {
            throw new NegocioException("El menú especial que se quiere quitar no está en el ítem.");
        }
    }

    public override decimal CalcularSubtotal(Evento evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return CalcularSubtotalBase(evento) + CalcularSubtotalEspeciales();
    }

    public override string GenerarDescripcion()
    {
        string descripcion = TituloItem + ": " + MenuBase.Nombre;

        if (menusEspeciales.Count > 0)
        {
            List<string> detalles = new List<string>();
            foreach (MenuEspecialSolicitado m in menusEspeciales)
            {
                string tipo = m.TipoInvitado == TipoInvitado.Adulto ? "adultos" : "niños";
                detalles.Add(m.Cantidad + " " + m.Tipo.Nombre + " (" + tipo + ")");
            }

            descripcion += ". Incluye: " + string.Join(", ", detalles);
        }

        return descripcion;
    }

    private int ContarEspeciales(TipoInvitado tipo)
    {
        int total = 0;
        foreach (MenuEspecialSolicitado m in menusEspeciales)
        {
            if (m.TipoInvitado == tipo)
            {
                total += m.Cantidad;
            }
        }

        return total;
    }

    /// <summary>Menú base para los invitados que no pidieron especial.</summary>
    private decimal CalcularSubtotalBase(Evento evento)
    {
        int especialesAdultos = ContarEspeciales(TipoInvitado.Adulto);
        int especialesNinos = ContarEspeciales(TipoInvitado.Nino);

        if (especialesAdultos > evento.CantidadAdultos)
        {
            throw new NegocioException(
                "Hay más menús especiales para adultos (" + especialesAdultos +
                ") que adultos invitados (" + evento.CantidadAdultos + ").");
        }

        if (especialesNinos > evento.CantidadNinos)
        {
            throw new NegocioException(
                "Hay más menús especiales para niños (" + especialesNinos +
                ") que niños invitados (" + evento.CantidadNinos + ").");
        }

        int adultosMenuBase = evento.CantidadAdultos - especialesAdultos;
        int ninosMenuBase = evento.CantidadNinos - especialesNinos;

        return adultosMenuBase * PrecioAdulto + ninosMenuBase * PrecioNino;
    }

    private decimal CalcularSubtotalEspeciales()
    {
        decimal total = 0m;
        foreach (MenuEspecialSolicitado m in menusEspeciales)
        {
            total += m.CalcularSubtotal();
        }

        return total;
    }
}
