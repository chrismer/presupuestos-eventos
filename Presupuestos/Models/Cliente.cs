using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

public class Cliente
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Email { get; private set; }
    public string Telefono { get; private set; }

    public Cliente(string nombre, string apellido, string email, string telefono)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new NegocioException("El nombre del cliente es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new NegocioException("El apellido del cliente es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new NegocioException("El email del cliente es obligatorio.");
        }

        string emailLimpio = email.Trim();
        if (!emailLimpio.Contains('@') || emailLimpio.Contains(' '))
        {
            throw new NegocioException("El email del cliente no tiene un formato válido.");
        }

        Nombre = nombre.Trim();
        Apellido = apellido.Trim();
        Email = emailLimpio;
        Telefono = telefono == null ? string.Empty : telefono.Trim();
    }

    public string NombreCompleto()
    {
        return Nombre + " " + Apellido;
    }

    /// <summary>Lo usa el repositorio al guardar.</summary>
    public void AsignarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "El id del cliente debe ser mayor a cero.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("El cliente ya tiene un id asignado.");
        }

        Id = id;
    }
}
