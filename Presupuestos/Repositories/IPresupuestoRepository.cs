using Presupuestos.Models;

namespace Presupuestos.Repositories;

public interface IPresupuestoRepository
{
    void Guardar(Presupuesto p);

    void Actualizar(Presupuesto p);

    List<Presupuesto> ObtenerTodos();

    Presupuesto? ObtenerPorId(int id);

    /// <summary>Número que tendrá el próximo presupuesto que se guarde. No lo reserva.</summary>
    string ObtenerSiguienteNumero();
}
