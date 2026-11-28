using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>Menú base del catálogo, con precio por adulto y por niño.</summary>
public class TipoMenuBase
{
    public int Id { get; private set; }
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

    /// <summary>Lo usa el repositorio al cargar el catálogo.</summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del menú base debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El menú base ya tiene un id asignado.");
        }

        Id = id;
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
