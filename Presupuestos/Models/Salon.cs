using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

public class Salon
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public decimal CostoBase { get; private set; }
    public int CapacidadMaxima { get; private set; }

    public Salon(string nombre, decimal costoBase, int capacidadMaxima)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new NegocioException("El nombre del salón es obligatorio.");
        }

        if (costoBase < 0)
        {
            throw new NegocioException("El costo base del salón no puede ser negativo.");
        }

        if (capacidadMaxima <= 0)
        {
            throw new NegocioException("La capacidad máxima del salón debe ser mayor a cero.");
        }

        Nombre = nombre.Trim();
        CostoBase = costoBase;
        CapacidadMaxima = capacidadMaxima;
    }

    public bool AdmiteInvitados(int cantidad)
    {
        if (cantidad < 0)
        {
            throw new NegocioException("La cantidad de invitados no puede ser negativa.");
        }

        return cantidad <= CapacidadMaxima;
    }

    /// <summary>Lo usa el repositorio al cargar el catálogo.</summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del salón debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El salón ya tiene un id asignado.");
        }

        Id = id;
    }
}
