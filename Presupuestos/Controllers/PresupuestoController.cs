using Presupuestos.Dtos;
using Presupuestos.Services;

namespace Presupuestos.Controllers;

/// <summary>
/// Recibe los pedidos de la vista y delega en los services. Sin reglas de negocio ni try/catch:
/// las NegocioException las atrapa la vista.
/// </summary>
public class PresupuestoController
{
    private readonly IPresupuestoService presupuestoService;
    private readonly ICatalogoService catalogoService;

    public PresupuestoController(IPresupuestoService presupuestoService, ICatalogoService catalogoService)
    {
        ArgumentNullException.ThrowIfNull(presupuestoService);
        ArgumentNullException.ThrowIfNull(catalogoService);

        this.presupuestoService = presupuestoService;
        this.catalogoService = catalogoService;
    }

    public CatalogoDto ObtenerCatalogo()
    {
        return catalogoService.ObtenerCatalogo();
    }

    public PresupuestoDto CalcularPresupuesto(EventoInputDto input)
    {
        return presupuestoService.Calcular(input);
    }

    public PresupuestoDto GuardarPresupuesto(EventoInputDto input)
    {
        return presupuestoService.CalcularYGuardar(input);
    }

    public List<PresupuestoDto> ObtenerHistorial()
    {
        return presupuestoService.ListarTodos();
    }

    public void Aprobar(int presupuestoId)
    {
        presupuestoService.Aprobar(presupuestoId);
    }

    public void Rechazar(int presupuestoId)
    {
        presupuestoService.Rechazar(presupuestoId);
    }

    public void ValidarMenuEspecial(MenuEspecialInputDto especial)
    {
        presupuestoService.ValidarMenuEspecial(especial);
    }

    public void ValidarServicio(ServicioInputDto servicio)
    {
        presupuestoService.ValidarServicio(servicio);
    }
}
