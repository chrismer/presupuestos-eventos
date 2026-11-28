namespace Presupuestos.Dtos;

public class PresupuestoDto
{
    public int Id { get; set; }
    public string NumeroPresupuesto { get; set; } = string.Empty;
    public DateTime FechaConfeccion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
    public string TelefonoCliente { get; set; } = string.Empty;
    public string NombreSalon { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public int DuracionHoras { get; set; }
    public int CantidadAdultos { get; set; }
    public int CantidadNinos { get; set; }
    public int TotalInvitados { get; set; }
    public List<ItemDto> Items { get; set; } = new List<ItemDto>();
    public decimal Total { get; set; }
    public string RutaPdf { get; set; } = string.Empty;
}
