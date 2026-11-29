using Presupuestos.Common.Excepciones;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Memoria;

/// <summary>
/// Repositorio en memoria para cualquier entidad. Singleton: el campo static existe una vez por cada T,
/// así que hay un Singleton por entidad (uno para Presupuesto, otro para Cliente, etc.).
/// </summary>
public sealed class MemoriaRepository<T> : IRepository<T> where T : Entidad
{
    private static MemoriaRepository<T>? instancia;

    private readonly List<T> entidades;
    private int ultimoId;

    private MemoriaRepository()
    {
        entidades = new List<T>();
        ultimoId = 0;
    }

    public static MemoriaRepository<T> ObtenerInstancia()
    {
        if (instancia == null)
        {
            instancia = new MemoriaRepository<T>();
        }

        return instancia;
    }

    public void Guardar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        ultimoId++;
        entidad.AsignarId(ultimoId);
        entidades.Add(entidad);
    }

    public void Actualizar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        // En memoria no hay nada que copiar: la lista guarda la misma referencia que se modificó.
        // El método existe porque es parte de la interfaz, y una implementación con base de datos sí escribe.
        if (ObtenerPorId(entidad.Id) == null)
        {
            throw new NegocioException("No existe el registro que se quiere actualizar.");
        }
    }

    public List<T> ObtenerTodos()
    {
        return new List<T>(entidades);
    }

    public T? ObtenerPorId(int id)
    {
        foreach (T entidad in entidades)
        {
            if (entidad.Id == id)
            {
                return entidad;
            }
        }

        return null;
    }
}
