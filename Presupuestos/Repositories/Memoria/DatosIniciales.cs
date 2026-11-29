using Presupuestos.Models;

namespace Presupuestos.Repositories.Memoria;

/// <summary>
/// Catálogo de ejemplo en pesos argentinos. Lo llama Program una sola vez. Usa Guardar, así los Id
/// los asigna el repositorio: 1, 2, 3… en el orden en que se cargan.
/// </summary>
public static class DatosIniciales
{
    public static void Cargar(
        IRepository<Salon> salonRepo,
        IRepository<TipoMenuBase> menuBaseRepo,
        IRepository<TipoMenuEspecial> menuEspecialRepo)
    {
        ArgumentNullException.ThrowIfNull(salonRepo);
        ArgumentNullException.ThrowIfNull(menuBaseRepo);
        ArgumentNullException.ThrowIfNull(menuEspecialRepo);

        salonRepo.Guardar(new Salon("Los Aromos", 1800000m, 150));
        salonRepo.Guardar(new Salon("Quinta La Arboleda", 2500000m, 250));
        salonRepo.Guardar(new Salon("Mirador", 1200000m, 80));

        menuBaseRepo.Guardar(new TipoMenuBase("Clásico", 28000m, 16000m));
        menuBaseRepo.Guardar(new TipoMenuBase("Parrilla argentina", 35000m, 19000m));
        menuBaseRepo.Guardar(new TipoMenuBase("Gourmet", 45000m, 25000m));

        menuEspecialRepo.Guardar(new TipoMenuEspecial("Vegetariano", 30000m, 17000m));
        menuEspecialRepo.Guardar(new TipoMenuEspecial("Celíaco", 33000m, 18500m));
        menuEspecialRepo.Guardar(new TipoMenuEspecial("Diabético", 31000m, 17500m));
        menuEspecialRepo.Guardar(new TipoMenuEspecial("Vegano", 32000m, 18000m));
    }
}
