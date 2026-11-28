using Presupuestos.Dtos;

namespace Presupuestos.Services;

public interface IPresupuestoService
{
    /// <summary>Calcula sin guardar ni exigir datos del cliente.</summary>
    PresupuestoDto Calcular(EventoInputDto input);

    /// <summary>Exige cliente, guarda, genera el PDF y devuelve el DTO con la ruta.</summary>
    PresupuestoDto CalcularYGuardar(EventoInputDto input);

    List<PresupuestoDto> ListarTodos();
}
