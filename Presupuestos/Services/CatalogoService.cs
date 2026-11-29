using Presupuestos.Dtos;
using Presupuestos.Mappers;
using Presupuestos.Models;
using Presupuestos.Repositories;

namespace Presupuestos.Services;

public class CatalogoService : ICatalogoService
{
    private readonly IRepository<Salon> salonRepo;
    private readonly IRepository<TipoMenuBase> menuBaseRepo;
    private readonly IRepository<TipoMenuEspecial> menuEspecialRepo;

    public CatalogoService(
        IRepository<Salon> salonRepo,
        IRepository<TipoMenuBase> menuBaseRepo,
        IRepository<TipoMenuEspecial> menuEspecialRepo)
    {
        ArgumentNullException.ThrowIfNull(salonRepo);
        ArgumentNullException.ThrowIfNull(menuBaseRepo);
        ArgumentNullException.ThrowIfNull(menuEspecialRepo);

        this.salonRepo = salonRepo;
        this.menuBaseRepo = menuBaseRepo;
        this.menuEspecialRepo = menuEspecialRepo;
    }

    public CatalogoDto ObtenerCatalogo()
    {
        CatalogoDto dto = new CatalogoDto();

        foreach (Salon s in salonRepo.ObtenerTodos())
        {
            dto.Salones.Add(CatalogoMapper.ASalonDto(s));
        }

        foreach (TipoMenuBase m in menuBaseRepo.ObtenerTodos())
        {
            dto.MenusBase.Add(CatalogoMapper.AMenuDto(m));
        }

        foreach (TipoMenuEspecial m in menuEspecialRepo.ObtenerTodos())
        {
            dto.MenusEspeciales.Add(CatalogoMapper.AMenuDto(m));
        }

        return dto;
    }
}
