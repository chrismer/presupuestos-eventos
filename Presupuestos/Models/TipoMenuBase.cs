using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>Menú base del catálogo, con precio por adulto y por niño.</summary>
public class TipoMenuBase : Entidad
{
    public string Nombre { get; private set; }
    public decimal CostoUnitarioAdulto { get; private set; }
    public decimal CostoUnitarioNino { get; private set; }
    public DateOnly UltimaFechaActualizacion { get; private set; }

    public TipoMenuBase(string nombre, decimal costoUnitarioAdulto, decimal costoUnitarioNino)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new NegocioException("El nombre del menú base es obligatorio.");
        }

        ValidarCostos(costoUnitarioAdulto, costoUnitarioNino);

        Nombre = nombre.Trim();
        CostoUnitarioAdulto = costoUnitarioAdulto;
        CostoUnitarioNino = costoUnitarioNino;
        UltimaFechaActualizacion = DateOnly.FromDateTime(DateTime.Today);
    }

    /// <summary>
    /// Reconstruye un menú base ya guardado, con su fecha de última actualización (el constructor usa la de hoy).
    /// </summary>
    public static TipoMenuBase Reconstruir(
        int id,
        string nombre,
        decimal costoUnitarioAdulto,
        decimal costoUnitarioNino,
        DateOnly ultimaFechaActualizacion)
    {
        // El constructor valida nombre y costos.
        TipoMenuBase menu = new TipoMenuBase(nombre, costoUnitarioAdulto, costoUnitarioNino);
        menu.AsignarId(id);
        menu.UltimaFechaActualizacion = ultimaFechaActualizacion;
        return menu;
    }

    public void ActualizarCostos(decimal nuevoAdulto, decimal nuevoNino)
    {
        ValidarCostos(nuevoAdulto, nuevoNino);

        CostoUnitarioAdulto = nuevoAdulto;
        CostoUnitarioNino = nuevoNino;
        UltimaFechaActualizacion = DateOnly.FromDateTime(DateTime.Today);
    }

    public decimal CostoPara(TipoInvitado tipoInvitado)
    {
        return tipoInvitado switch
        {
            TipoInvitado.Adulto => CostoUnitarioAdulto,
            TipoInvitado.Nino => CostoUnitarioNino,
            _ => throw new NegocioException("El tipo de invitado no es válido.")
        };
    }

    private static void ValidarCostos(decimal costoAdulto, decimal costoNino)
    {
        if (costoAdulto <= 0)
        {
            throw new NegocioException("El costo por adulto del menú base debe ser mayor a cero.");
        }

        if (costoNino <= 0)
        {
            throw new NegocioException("El costo por niño del menú base debe ser mayor a cero.");
        }
    }
}
