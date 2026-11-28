using System.Globalization;

namespace Presupuestos.Common;

/// <summary>Formato de pesos argentinos. Lo usan la vista y PdfService; Models no lo usa.</summary>
public static class FormatoMoneda
{
    private static readonly CultureInfo CulturaArgentina = new CultureInfo("es-AR");

    public static string Formatear(decimal monto)
    {
        return monto.ToString("C", CulturaArgentina);
    }
}
