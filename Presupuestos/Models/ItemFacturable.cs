using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>
/// Base común de los ítems del presupuesto: id y título. Cada subclase decide cómo se calcula
/// su subtotal y cómo se describe. Hereda de Entidad sólo para no repetir el Id: los ítems no
/// tienen repositorio propio y nadie les llama AsignarId.
/// </summary>
public abstract class ItemFacturable : Entidad, IFacturable
{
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
}
