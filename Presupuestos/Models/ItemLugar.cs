using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>Alquiler del salón. Costo fijo: no depende de la cantidad de invitados.</summary>
public class ItemLugar : ItemFacturable
{
    public string NombreSalon { get; private set; }
    public decimal CostoItem { get; private set; }

    public ItemLugar(string tituloItem, string nombreSalon, decimal costoItem)
        : base(tituloItem)
    {
        if (string.IsNullOrWhiteSpace(nombreSalon))
        {
            throw new NegocioException("El nombre del salón es obligatorio.");
        }

        if (costoItem < 0)
        {
            throw new NegocioException("El costo del salón no puede ser negativo.");
        }

        NombreSalon = nombreSalon.Trim();
        CostoItem = costoItem;
    }

    public override decimal CalcularSubtotal(Evento evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return CostoItem;
    }

    public override string GenerarDescripcion()
    {
        return TituloItem + ": " + NombreSalon;
    }
}
