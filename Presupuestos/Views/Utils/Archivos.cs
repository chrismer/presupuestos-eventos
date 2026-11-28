using System.Diagnostics;

namespace Presupuestos.Views.Utils;

/// <summary>Abre archivos con el programa predeterminado de Windows.</summary>
public static class Archivos
{
    public static void Abrir(string ruta)
    {
        ProcessStartInfo inicio = new ProcessStartInfo(ruta);
        inicio.UseShellExecute = true;
        Process.Start(inicio);
    }
}
