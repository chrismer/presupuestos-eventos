using Npgsql;
using Presupuestos.Common.Excepciones;
using Presupuestos.Data;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Postgres;

/// <summary>
/// Base común de los repositorios PostgreSQL: caché, Guardar, Actualizar, ObtenerTodos y ObtenerPorId.
/// Cada subclase sólo sabe leer su tabla, insertar una fila y actualizarla.
///
/// Caché: es una app de escritorio de un solo usuario, y el formulario recalcula en cada cambio
/// (cada recálculo recorre presupuestos y busca salón y menús). Por eso cada repositorio lee su
/// tabla UNA sola vez, la primera vez que se usa, y después todo sale de la lista. Guardar y
/// Actualizar escriben en la base y mantienen la lista; la tabla nunca se vuelve a leer, así un
/// presupuesto recién guardado no aparece dos veces ni se repite el número.
/// </summary>
public abstract class PgRepository<T> : IRepository<T> where T : Entidad
{
    protected readonly ConexionDb conexion;
    private List<T>? cache;

    protected PgRepository(ConexionDb conexion)
    {
        ArgumentNullException.ThrowIfNull(conexion);

        this.conexion = conexion;
    }

    public void Guardar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        if (entidad.Id != 0)
        {
            throw new InvalidOperationException("La entidad ya está guardada.");
        }

        List<T> lista = ObtenerCache();

        // Insertar sólo vuelve si la escritura terminó bien (en Presupuesto, después del commit).
        int id = Insertar(entidad);
        entidad.AsignarId(id);
        lista.Add(entidad);
    }

    public void Actualizar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        List<T> lista = ObtenerCache();
        if (!ExisteEn(lista, entidad.Id))
        {
            throw new NegocioException("No existe el registro que se quiere actualizar.");
        }

        // La lista ya tiene la misma referencia: sólo falta escribir en la base.
        ActualizarFila(entidad);
    }

    public List<T> ObtenerTodos()
    {
        return new List<T>(ObtenerCache());
    }

    public T? ObtenerPorId(int id)
    {
        foreach (T entidad in ObtenerCache())
        {
            if (entidad.Id == id)
            {
                return entidad;
            }
        }

        return null;
    }

    /// <summary>Lee todas las filas de la tabla y las convierte en objetos de dominio.</summary>
    protected abstract List<T> LeerTodas();

    /// <summary>INSERT ... RETURNING id. Devuelve el id generado.</summary>
    protected abstract int Insertar(T entidad);

    /// <summary>UPDATE de las columnas de la entidad.</summary>
    protected abstract void ActualizarFila(T entidad);

    /// <summary>Valor para un parámetro que puede ser null.</summary>
    protected static object ValorONulo(object? valor)
    {
        return valor ?? DBNull.Value;
    }

    protected static string? LeerTextoONulo(NpgsqlDataReader lector, int columna)
    {
        return lector.IsDBNull(columna) ? null : lector.GetString(columna);
    }

    protected static decimal? LeerDecimalONulo(NpgsqlDataReader lector, int columna)
    {
        return lector.IsDBNull(columna) ? null : lector.GetDecimal(columna);
    }

    protected static int? LeerEnteroONulo(NpgsqlDataReader lector, int columna)
    {
        return lector.IsDBNull(columna) ? null : lector.GetInt32(columna);
    }

    private List<T> ObtenerCache()
    {
        if (cache == null)
        {
            cache = LeerTodas();
        }

        return cache;
    }

    private static bool ExisteEn(List<T> lista, int id)
    {
        foreach (T entidad in lista)
        {
            if (entidad.Id == id)
            {
                return true;
            }
        }

        return false;
    }
}
