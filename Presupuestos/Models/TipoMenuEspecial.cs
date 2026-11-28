using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>Menú especial del catálogo (vegetariano, celíaco, etc.), con precio por adulto y por niño.</summary>
public class TipoMenuEspecial
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public decimal CostoUnitarioAdulto { get; private set; }
    public decimal CostoUnitarioNino { get; private set; }

    public TipoMenuEspecial(string nombre, decimal costoUnitarioAdulto, decimal costoUnitarioNino)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new NegocioException("El nombre del menú especial es obligatorio.");
        }

        if (costoUnitarioAdulto <= 0)
        {
            throw new NegocioException("El costo por adulto del menú especial debe ser mayor a cero.");
        }

        if (costoUnitarioNino <= 0)
        {
            throw new NegocioException("El costo por niño del menú especial debe ser mayor a cero.");
        }

        Nombre = nombre.Trim();
        CostoUnitarioAdulto = costoUnitarioAdulto;
        CostoUnitarioNino = costoUnitarioNino;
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
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del menú especial debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El menú especial ya tiene un id asignado.");
        }

        Id = id;
    }
}
