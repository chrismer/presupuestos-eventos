using Presupuestos.Models;

namespace Presupuestos.Repositories;

/// <summary>
/// Única interfaz de repositorio. Las búsquedas específicas (por email, siguiente número, etc.)
/// las hacen los services sobre ObtenerTodos().
/// </summary>
public interface IRepository<T> where T : Entidad
{
    /// <summary>Guarda la entidad y le asigna el Id.</summary>
    void Guardar(T entidad);

    void Actualizar(T entidad);

    List<T> ObtenerTodos();

    T? ObtenerPorId(int id);
}
