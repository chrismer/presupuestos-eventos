using Presupuestos.Dtos;

namespace Presupuestos.Services;

public interface IPdfService
{
    /// <summary>Genera el PDF del presupuesto y devuelve la ruta completa del archivo.</summary>
    string GenerarPdf(PresupuestoDto presupuesto);
}
