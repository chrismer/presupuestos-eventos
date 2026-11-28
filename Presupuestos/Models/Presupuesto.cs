using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

public class Presupuesto
{
    private readonly List<IFacturable> items;

    public int Id { get; private set; }
    public string NumeroPresupuesto { get; private set; }
    public DateTime FechaConfeccion { get; private set; }
    public EstadoPresupuesto Estado { get; private set; }

    /// <summary>
    /// Puede ser null mientras se calcula sin datos del cliente (Calcular).
    /// CalcularYGuardar exige que exista.
    /// </summary>
    public Cliente? Cliente { get; private set; }

    public Evento Evento { get; private set; }
    public string? RutaPdf { get; private set; }

    public Presupuesto(string numeroPresupuesto, Cliente? cliente, Evento evento)
    {
        if (string.IsNullOrWhiteSpace(numeroPresupuesto))
        {
            throw new NegocioException("El número de presupuesto es obligatorio.");
        }

        ArgumentNullException.ThrowIfNull(evento);

        NumeroPresupuesto = numeroPresupuesto.Trim();
        Cliente = cliente;
        Evento = evento;
        FechaConfeccion = DateTime.Now;
        Estado = EstadoPresupuesto.Pendiente;
        items = new List<IFacturable>();
    }

    public void AgregarItem(IFacturable item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (!PuedeActualizarse())
        {
            throw new NegocioException(
                "No se pueden agregar ítems: el presupuesto está " + Estado + " y sólo se modifica si está Pendiente.");
        }

        if (items.Contains(item))
        {
            throw new NegocioException("El ítem ya está en el presupuesto.");
        }

        items.Add(item);
    }

    public void QuitarItem(IFacturable item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (!PuedeActualizarse())
        {
            throw new NegocioException(
                "No se pueden quitar ítems: el presupuesto está " + Estado + " y sólo se modifica si está Pendiente.");
        }

        if (!items.Remove(item))
        {
            throw new NegocioException("El ítem que se quiere quitar no está en el presupuesto.");
        }
    }

    public IReadOnlyList<IFacturable> ObtenerItems()
    {
        return items.AsReadOnly();
    }

    public decimal CalcularTotal()
    {
        decimal total = 0m;
        foreach (IFacturable item in items)
        {
            total += item.CalcularSubtotal(Evento);
        }

        return total;
    }

    /// <summary>Sólo un presupuesto Pendiente cambia de estado, y no puede volver a Pendiente.</summary>
    public void CambiarEstado(EstadoPresupuesto nuevoEstado)
    {
        if (!Enum.IsDefined(nuevoEstado))
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        if (Estado != EstadoPresupuesto.Pendiente)
        {
            throw new NegocioException(
                "El presupuesto ya está " + Estado + " y no puede cambiar de estado.");
        }

        if (nuevoEstado == EstadoPresupuesto.Pendiente)
        {
            throw new NegocioException("El presupuesto ya está Pendiente.");
        }

        Estado = nuevoEstado;
    }

    public bool PuedeActualizarse()
    {
        return Estado == EstadoPresupuesto.Pendiente;
    }

    /// <summary>Pendiente y Aprobado ocupan el salón; Rechazado y Vencido lo liberan.</summary>
    public bool BloqueaSalon()
    {
        return Estado == EstadoPresupuesto.Pendiente || Estado == EstadoPresupuesto.Aprobado;
    }

    public void AsignarRutaPdf(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new NegocioException("La ruta del PDF es obligatoria.");
        }

        RutaPdf = ruta.Trim();
    }

    /// <summary>Lo usa el repositorio al guardar.</summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del presupuesto debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El presupuesto ya tiene un id asignado.");
        }

        Id = id;
    }
}
