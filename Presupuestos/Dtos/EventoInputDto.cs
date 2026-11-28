namespace Presupuestos.Dtos;

/// <summary>Lo que la vista leyó del formulario. Lo convierte a dominio PresupuestoService.ArmarPresupuesto.</summary>
public class EventoInputDto
{
    public string NombreCliente { get; set; } = string.Empty;
    public string ApellidoCliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
    public string TelefonoCliente { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public int DuracionHoras { get; set; }
    public int CantidadAdultos { get; set; }
    public int CantidadNinos { get; set; }
    public int SalonId { get; set; }
    public int MenuBaseId { get; set; }
    public List<MenuEspecialInputDto> MenusEspeciales { get; set; } = new List<MenuEspecialInputDto>();
    public List<ServicioInputDto> ServiciosAdicionales { get; set; } = new List<ServicioInputDto>();
}
