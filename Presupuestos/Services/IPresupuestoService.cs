using Presupuestos.Dtos;

namespace Presupuestos.Services;

public interface IPresupuestoService
{
    /// <summary>Calcula sin guardar ni exigir datos del cliente.</summary>
    PresupuestoDto Calcular(EventoInputDto input);

    /// <summary>Exige cliente, guarda, genera el PDF y devuelve el DTO con la ruta.</summary>
    PresupuestoDto CalcularYGuardar(EventoInputDto input);

    List<PresupuestoDto> ListarTodos();

    /// <summary>Tira NegocioException si el pedido de menú especial no es válido.</summary>
    void ValidarMenuEspecial(MenuEspecialInputDto especial);

    /// <summary>Tira NegocioException si el servicio adicional no es válido.</summary>
    void ValidarServicio(ServicioInputDto servicio);
}
