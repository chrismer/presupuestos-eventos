using Presupuestos.Common.Excepciones;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Memoria;

public sealed class PresupuestoMemoriaRepository : IPresupuestoRepository
{
    private static PresupuestoMemoriaRepository? instancia;

    private readonly List<Presupuesto> presupuestos;
    private int ultimoId;

    private PresupuestoMemoriaRepository()
    {
        presupuestos = new List<Presupuesto>();
        ultimoId = 0;
    }

    public static PresupuestoMemoriaRepository ObtenerInstancia()
    {
        if (instancia == null)
        {
            instancia = new PresupuestoMemoriaRepository();
        }

        return instancia;
    }

    public void Guardar(Presupuesto p)
    {
        ArgumentNullException.ThrowIfNull(p);

        ultimoId++;
        p.AsignarId(ultimoId);
        presupuestos.Add(p);
    }

    public void Actualizar(Presupuesto p)
    {
        ArgumentNullException.ThrowIfNull(p);

        // En memoria no hay nada que copiar: la lista guarda la misma referencia que se modificó.
        // El método existe porque es parte de la interfaz, y la implementación Postgres sí escribe en la base.
        if (!presupuestos.Contains(p))
        {
            throw new NegocioException("No existe el presupuesto " + p.NumeroPresupuesto + " para actualizar.");
        }
    }

    public List<Presupuesto> ObtenerTodos()
    {
        return new List<Presupuesto>(presupuestos);
    }

    public Presupuesto? ObtenerPorId(int id)
    {
        foreach (Presupuesto p in presupuestos)
        {
            if (p.Id == id)
            {
                return p;
            }
        }

        return null;
    }

    public string ObtenerSiguienteNumero()
    {
        int siguiente = presupuestos.Count + 1;
        return "P-" + siguiente.ToString("D4");
    }
}
