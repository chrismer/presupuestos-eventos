using Presupuestos.Common.Excepciones;
using Presupuestos.Dtos;
using Presupuestos.Mappers;
using Presupuestos.Models;
using Presupuestos.Repositories;

namespace Presupuestos.Services;

public class PresupuestoService : IPresupuestoService
{
    private const string NumeroSinGuardar = "Sin guardar";
    private const string TituloSalon = "Salón";
    private const string TituloMenu = "Menú";
    private const string TituloServicio = "Servicio adicional";

    private readonly IPresupuestoRepository presupuestoRepo;
    private readonly ICatalogoRepository catalogoRepo;
    private readonly IClienteRepository clienteRepo;
    private readonly IPdfService pdfService;

    public PresupuestoService(
        IPresupuestoRepository presupuestoRepo,
        ICatalogoRepository catalogoRepo,
        IClienteRepository clienteRepo,
        IPdfService pdfService)
    {
        ArgumentNullException.ThrowIfNull(presupuestoRepo);
        ArgumentNullException.ThrowIfNull(catalogoRepo);
        ArgumentNullException.ThrowIfNull(clienteRepo);
        ArgumentNullException.ThrowIfNull(pdfService);

        this.presupuestoRepo = presupuestoRepo;
        this.catalogoRepo = catalogoRepo;
        this.clienteRepo = clienteRepo;
        this.pdfService = pdfService;
    }

    public PresupuestoDto Calcular(EventoInputDto input)
    {
        Presupuesto presupuesto = ArmarPresupuesto(input, NumeroSinGuardar, null);
        return PresupuestoMapper.ADto(presupuesto);
    }

    public PresupuestoDto CalcularYGuardar(EventoInputDto input)
    {
        ArgumentNullException.ThrowIfNull(input);

        // 1. Datos obligatorios del cliente.
        ValidarDatosCliente(input);

        // 2. Cliente: se reusa si ya existe ese email; si no, se crea pero todavía no se guarda.
        Cliente? clienteExistente = clienteRepo.BuscarPorEmail(input.EmailCliente);
        bool esClienteNuevo = clienteExistente == null;
        Cliente cliente = clienteExistente
            ?? new Cliente(input.NombreCliente, input.ApellidoCliente, input.EmailCliente, input.TelefonoCliente);

        // 3. Número definitivo y armado completo (ArmarPresupuesto termina con CalcularTotal).
        string numero = presupuestoRepo.ObtenerSiguienteNumero();
        Presupuesto presupuesto = ArmarPresupuesto(input, numero, cliente);

        // Recién con todo válido se guarda: primero el cliente nuevo, después el presupuesto.
        if (esClienteNuevo)
        {
            clienteRepo.Guardar(cliente);
        }

        presupuestoRepo.Guardar(presupuesto);

        // 4. PDF y ruta.
        PresupuestoDto dto = PresupuestoMapper.ADto(presupuesto);
        string ruta;
        try
        {
            ruta = pdfService.GenerarPdf(dto);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // 5. El presupuesto ya quedó guardado; sólo falló el archivo.
            throw new NegocioException(
                "El presupuesto se guardó con el número " + numero + ", pero no se pudo generar el PDF: " + ex.Message,
                ex);
        }

        presupuesto.AsignarRutaPdf(ruta);
        presupuestoRepo.Actualizar(presupuesto);

        return PresupuestoMapper.ADto(presupuesto);
    }

    public List<PresupuestoDto> ListarTodos()
    {
        List<PresupuestoDto> resultado = new List<PresupuestoDto>();
        foreach (Presupuesto p in presupuestoRepo.ObtenerTodos())
        {
            resultado.Add(PresupuestoMapper.ADto(p));
        }

        return resultado;
    }

    public void Aprobar(int presupuestoId)
    {
        CambiarEstado(presupuestoId, EstadoPresupuesto.Aprobado);
    }

    public void Rechazar(int presupuestoId)
    {
        CambiarEstado(presupuestoId, EstadoPresupuesto.Rechazado);
    }

    private void CambiarEstado(int presupuestoId, EstadoPresupuesto nuevoEstado)
    {
        Presupuesto? presupuesto = presupuestoRepo.ObtenerPorId(presupuestoId);
        if (presupuesto == null)
        {
            throw new NegocioException("No existe el presupuesto elegido.");
        }

        // CambiarEstado impide cambiar un presupuesto que no está Pendiente.
        presupuesto.CambiarEstado(nuevoEstado);
        presupuestoRepo.Actualizar(presupuesto);
    }

    /// <summary>La regla de superposición vive en Evento; acá sólo se recorre y se pregunta.</summary>
    private void ValidarDisponibilidad(Evento evento)
    {
        foreach (Presupuesto existente in presupuestoRepo.ObtenerTodos())
        {
            if (existente.BloqueaSalon() && existente.Evento.SeSuperponeCon(evento))
            {
                throw new NegocioException(
                    "El salón " + evento.Salon.Nombre + " ya está ocupado el " +
                    existente.Evento.Inicio().ToString("dd/MM/yyyy") + " de " +
                    existente.Evento.Inicio().ToString("HH:mm") + " a " +
                    existente.Evento.Fin().ToString("HH:mm") +
                    " (presupuesto " + existente.NumeroPresupuesto + ").");
            }
        }
    }

    public void ValidarMenuEspecial(MenuEspecialInputDto especial)
    {
        // Se construye el objeto de dominio sólo para que valide; después se descarta.
        CrearMenuEspecial(especial);
    }

    public void ValidarServicio(ServicioInputDto servicio)
    {
        // Se construye el objeto de dominio sólo para que valide; después se descarta.
        CrearServicio(servicio);
    }

    private MenuEspecialSolicitado CrearMenuEspecial(MenuEspecialInputDto especial)
    {
        ArgumentNullException.ThrowIfNull(especial);

        TipoMenuEspecial? tipo = catalogoRepo.ObtenerMenuEspecialPorId(especial.MenuEspecialId);
        if (tipo == null)
        {
            throw new NegocioException("Uno de los menús especiales elegidos no existe en el catálogo.");
        }

        TipoInvitado tipoInvitado = PresupuestoMapper.ATipoInvitado(especial.TipoInvitado);
        return new MenuEspecialSolicitado(tipo, tipoInvitado, especial.Cantidad);
    }

    private static ItemServicioAdicional CrearServicio(ServicioInputDto servicio)
    {
        ArgumentNullException.ThrowIfNull(servicio);

        return new ItemServicioAdicional(TituloServicio, servicio.Descripcion, servicio.Monto);
    }

    private static void ValidarDatosCliente(EventoInputDto input)
    {
        if (string.IsNullOrWhiteSpace(input.NombreCliente))
        {
            throw new NegocioException("Para guardar el presupuesto ingresá el nombre del cliente.");
        }

        if (string.IsNullOrWhiteSpace(input.ApellidoCliente))
        {
            throw new NegocioException("Para guardar el presupuesto ingresá el apellido del cliente.");
        }

        if (string.IsNullOrWhiteSpace(input.EmailCliente))
        {
            throw new NegocioException("Para guardar el presupuesto ingresá el email del cliente.");
        }
    }

    private Presupuesto ArmarPresupuesto(EventoInputDto input, string numero, Cliente? cliente)
    {
        ArgumentNullException.ThrowIfNull(input);

        Salon? salon = catalogoRepo.ObtenerSalonPorId(input.SalonId);
        if (salon == null)
        {
            throw new NegocioException("Elegí un salón de la lista.");
        }

        Evento evento = new Evento(
            input.FechaEvento,
            input.HoraInicio,
            input.DuracionHoras,
            input.CantidadAdultos,
            input.CantidadNinos,
            salon);

        ValidarDisponibilidad(evento);

        Presupuesto presupuesto = new Presupuesto(numero, cliente, evento);

        foreach (IFacturable item in ArmarItems(input, evento))
        {
            presupuesto.AgregarItem(item);
        }

        // El dominio valida al calcular (por ejemplo, más menús especiales que invitados).
        // Se fuerza acá para que el error salga antes de guardar, y no después.
        presupuesto.CalcularTotal();

        return presupuesto;
    }

    private List<IFacturable> ArmarItems(EventoInputDto input, Evento evento)
    {
        List<IFacturable> items = new List<IFacturable>();

        Salon salon = evento.Salon;
        int totalInvitados = evento.CalcularTotalInvitados();
        if (!salon.AdmiteInvitados(totalInvitados))
        {
            throw new NegocioException(
                "El salón " + salon.Nombre + " admite hasta " + salon.CapacidadMaxima +
                " invitados y el evento tiene " + totalInvitados + ".");
        }

        items.Add(new ItemLugar(TituloSalon, salon.Nombre, salon.CostoBase));

        TipoMenuBase? menuBase = catalogoRepo.ObtenerMenuBasePorId(input.MenuBaseId);
        if (menuBase == null)
        {
            throw new NegocioException("Elegí un menú base de la lista.");
        }

        ItemMenu itemMenu = new ItemMenu(TituloMenu, menuBase);
        foreach (MenuEspecialInputDto especial in input.MenusEspeciales)
        {
            itemMenu.AgregarMenuEspecial(CrearMenuEspecial(especial));
        }

        items.Add(itemMenu);

        foreach (ServicioInputDto servicio in input.ServiciosAdicionales)
        {
            items.Add(CrearServicio(servicio));
        }

        return items;
    }
}
