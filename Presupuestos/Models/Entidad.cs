namespace Presupuestos.Models;

/// <summary>
/// Base de todo lo que se guarda en un repositorio: tiene un Id que asigna el repositorio al guardar.
/// </summary>
public abstract class Entidad
{
    public int Id { get; private set; }

    /// <summary>
    /// Lo usa el repositorio al guardar. Los dos errores son bugs, nunca datos mal cargados por el usuario.
    /// </summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("La entidad ya tiene un id asignado.");
        }

        Id = id;
    }
}
