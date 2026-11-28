namespace Presupuestos.Dtos;

/// <summary>Sirve tanto para menús base como para menús especiales.</summary>
public class MenuDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal CostoAdulto { get; set; }
    public decimal CostoNino { get; set; }
}
