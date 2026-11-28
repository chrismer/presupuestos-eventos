using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>Servicio extra (DJ, decoración, fotografía...). Costo fijo: no depende de invitados.</summary>
public class ItemServicioAdicional : ItemFacturable
{
    public string DetalleServicio { get; private set; }
    public decimal CostoItem { get; private set; }

    public ItemServicioAdicional(string tituloItem, string detalleServicio, decimal costoItem)
        : base(tituloItem)
    {
        if (string.IsNullOrWhiteSpace(detalleServicio))
        {
            throw new NegocioException("El detalle del servicio adicional es obligatorio.");
        }

        if (costoItem <= 0)
        {
            throw new NegocioException("El monto del servicio adicional debe ser mayor a cero.");
        }

        DetalleServicio = detalleServicio.Trim();
        CostoItem = costoItem;
    }

    public override decimal CalcularSubtotal(Evento evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return CostoItem;
    }

    public override string GenerarDescripcion()
    {
        return TituloItem + ": " + DetalleServicio;
    }
}
