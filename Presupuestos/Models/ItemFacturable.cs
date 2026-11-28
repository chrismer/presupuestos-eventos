using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>
/// Base común de los ítems del presupuesto: id y título. Cada subclase decide cómo se calcula
/// su subtotal y cómo se describe.
/// </summary>
public abstract class ItemFacturable : IFacturable
{
    public int Id { get; private set; }
    public string TituloItem { get; private set; }

    protected ItemFacturable(string tituloItem)
    {
        if (string.IsNullOrWhiteSpace(tituloItem))
        {
            throw new NegocioException("El título del ítem es obligatorio.");
        }

        TituloItem = tituloItem.Trim();
    }

    public abstract decimal CalcularSubtotal(Evento evento);

    public abstract string GenerarDescripcion();

    /// <summary>Lo usa el repositorio al guardar.</summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del ítem debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El ítem ya tiene un id asignado.");
        }

        Id = id;
    }
}
