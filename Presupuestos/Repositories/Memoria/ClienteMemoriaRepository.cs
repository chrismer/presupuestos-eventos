using Presupuestos.Common.Excepciones;
using Presupuestos.Models;

namespace Presupuestos.Repositories.Memoria;

public sealed class ClienteMemoriaRepository : IClienteRepository
{
    private static ClienteMemoriaRepository? instancia;

    private readonly List<Cliente> clientes;
    private int ultimoId;

    private ClienteMemoriaRepository()
    {
        clientes = new List<Cliente>();
        ultimoId = 0;
    }

    public static ClienteMemoriaRepository ObtenerInstancia()
    {
        if (instancia == null)
        {
            instancia = new ClienteMemoriaRepository();
        }

        return instancia;
    }

    public void Guardar(Cliente c)
    {
        ArgumentNullException.ThrowIfNull(c);

        if (BuscarPorEmail(c.Email) != null)
        {
            throw new NegocioException("Ya existe un cliente con el email " + c.Email + ".");
        }

        ultimoId++;
        c.AsignarId(ultimoId);
        clientes.Add(c);
    }

    public Cliente? BuscarPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        string buscado = email.Trim();
        foreach (Cliente c in clientes)
        {
            if (string.Equals(c.Email, buscado, StringComparison.OrdinalIgnoreCase))
            {
                return c;
            }
        }

        return null;
    }
}
