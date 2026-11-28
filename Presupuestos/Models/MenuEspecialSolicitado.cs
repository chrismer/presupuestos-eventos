using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>
/// Pedido de un menú especial para cierta cantidad de invitados de un tipo (adulto o niño).
/// El precio se copia del catálogo al crearse, así un cambio posterior de precios no lo altera.
/// </summary>
public class MenuEspecialSolicitado
{
    /// <summary>Referencia al catálogo, sólo para el nombre.</summary>
    public TipoMenuEspecial Tipo { get; private set; }
    public TipoInvitado TipoInvitado { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }

    public MenuEspecialSolicitado(TipoMenuEspecial tipo, TipoInvitado tipoInvitado, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(tipo);

        if (!Enum.IsDefined(tipoInvitado))
        {
            throw new NegocioException("El tipo de invitado del menú especial no es válido.");
        }

        if (cantidad <= 0)
        {
            throw new NegocioException("La cantidad de un menú especial debe ser mayor a cero.");
        }

        Tipo = tipo;
        TipoInvitado = tipoInvitado;
        Cantidad = cantidad;
        PrecioUnitario = tipo.CostoPara(tipoInvitado);
    }

    public decimal CalcularSubtotal()
    {
        return Cantidad * PrecioUnitario;
    }

    /// <summary>Lo usa ItemMenu cuando se pide otra vez el mismo menú para el mismo tipo de invitado.</summary>
    internal void SumarCantidad(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new NegocioException("La cantidad de un menú especial debe ser mayor a cero.");
        }

        Cantidad += cantidad;
    }
}
