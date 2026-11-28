using Presupuestos.Dtos;
using Presupuestos.Models;

namespace Presupuestos.Mappers;

/// <summary>Traducción pura del catálogo de dominio a DTOs.</summary>
public static class CatalogoMapper
{
    public static SalonDto ASalonDto(Salon s)
    {
        ArgumentNullException.ThrowIfNull(s);

        SalonDto dto = new SalonDto();
        dto.Id = s.Id;
        dto.Nombre = s.Nombre;
        dto.CostoBase = s.CostoBase;
        return dto;
    }

    public static MenuDto AMenuDto(TipoMenuBase m)
    {
        ArgumentNullException.ThrowIfNull(m);

        MenuDto dto = new MenuDto();
        dto.Id = m.Id;
        dto.Nombre = m.Nombre;
        dto.CostoAdulto = m.CostoUnitarioAdulto;
        dto.CostoNino = m.CostoUnitarioNino;
        return dto;
    }

    public static MenuDto AMenuDto(TipoMenuEspecial m)
    {
        ArgumentNullException.ThrowIfNull(m);

        MenuDto dto = new MenuDto();
        dto.Id = m.Id;
        dto.Nombre = m.Nombre;
        dto.CostoAdulto = m.CostoUnitarioAdulto;
        dto.CostoNino = m.CostoUnitarioNino;
        return dto;
    }
}
