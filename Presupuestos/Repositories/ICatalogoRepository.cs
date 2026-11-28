using Presupuestos.Models;

namespace Presupuestos.Repositories;

public interface ICatalogoRepository
{
    List<Salon> ObtenerSalones();

    Salon? ObtenerSalonPorId(int id);

    List<TipoMenuBase> ObtenerMenusBase();

    TipoMenuBase? ObtenerMenuBasePorId(int id);

    List<TipoMenuEspecial> ObtenerMenusEspeciales();

    TipoMenuEspecial? ObtenerMenuEspecialPorId(int id);
}
