namespace Presupuestos.Common.Excepciones;

/// <summary>
/// Error de regla de negocio. La tiran el dominio y los services; la vista atrapa sólo esta
/// excepción y muestra su mensaje al usuario.
/// </summary>
public class NegocioException : Exception
{
    public NegocioException(string mensaje)
        : base(mensaje)
    {
    }

    public NegocioException(string mensaje, Exception causa)
        : base(mensaje, causa)
    {
    }
}
