namespace Presupuestos.Models;

/// <summary>Contrato de todo lo que se puede cobrar en un presupuesto.</summary>
public interface IFacturable
{
    decimal CalcularSubtotal(Evento evento);

    string GenerarDescripcion();
}
