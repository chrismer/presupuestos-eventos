namespace Presupuestos.Views.Utils;

/// <summary>Cuadros de diálogo estándar de la aplicación.</summary>
public static class Mensajes
{
    private const string Titulo = "Presupuestos";

    public static void Error(string mensaje)
    {
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void Advertencia(string mensaje)
    {
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Informacion(string mensaje)
    {
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Pregunta sí/no. Devuelve true si el usuario eligió Sí.</summary>
    public static bool Confirmar(string pregunta)
    {
        DialogResult respuesta = MessageBox.Show(pregunta, Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return respuesta == DialogResult.Yes;
    }
}
