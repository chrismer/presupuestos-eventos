using Presupuestos.Dtos;
using Presupuestos.Mappers;
using Presupuestos.Models;
using Presupuestos.Repositories;

namespace Presupuestos.Services;

public class CatalogoService : ICatalogoService
{
    private readonly ICatalogoRepository catalogoRepo;

    public CatalogoService(ICatalogoRepository catalogoRepo)
    {
        ArgumentNullException.ThrowIfNull(catalogoRepo);

        this.catalogoRepo = catalogoRepo;
    }

    public CatalogoDto ObtenerCatalogo()
    {
        CatalogoDto dto = new CatalogoDto();

        foreach (Salon s in catalogoRepo.ObtenerSalones())
        {
            dto.Salones.Add(CatalogoMapper.ASalonDto(s));
        }

        foreach (TipoMenuBase m in catalogoRepo.ObtenerMenusBase())
        {
            dto.MenusBase.Add(CatalogoMapper.AMenuDto(m));
        }

        foreach (TipoMenuEspecial m in catalogoRepo.ObtenerMenusEspeciales())
        {
            dto.MenusEspeciales.Add(CatalogoMapper.AMenuDto(m));
        }

        return dto;
    }
}
