using Presupuestos.Models;

namespace Presupuestos.Repositories;

public interface IClienteRepository
{
    void Guardar(Cliente c);

    Cliente? BuscarPorEmail(string email);
}
