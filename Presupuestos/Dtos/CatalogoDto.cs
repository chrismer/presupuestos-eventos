namespace Presupuestos.Dtos;

public class CatalogoDto
{
    public List<SalonDto> Salones { get; set; } = new List<SalonDto>();
    public List<MenuDto> MenusBase { get; set; } = new List<MenuDto>();
    public List<MenuDto> MenusEspeciales { get; set; } = new List<MenuDto>();
}
