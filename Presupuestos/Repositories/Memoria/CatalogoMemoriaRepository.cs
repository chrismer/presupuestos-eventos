using Presupuestos.Models;

namespace Presupuestos.Repositories.Memoria;

public sealed class CatalogoMemoriaRepository : ICatalogoRepository
{
    private static CatalogoMemoriaRepository? instancia;

    private readonly List<Salon> salones;
    private readonly List<TipoMenuBase> menusBase;
    private readonly List<TipoMenuEspecial> menusEspeciales;

    private CatalogoMemoriaRepository()
    {
        salones = new List<Salon>();
        menusBase = new List<TipoMenuBase>();
        menusEspeciales = new List<TipoMenuEspecial>();

        CargarDatosDeEjemplo();
    }

    public static CatalogoMemoriaRepository ObtenerInstancia()
    {
        if (instancia == null)
        {
            instancia = new CatalogoMemoriaRepository();
        }

        return instancia;
    }

    public List<Salon> ObtenerSalones()
    {
        return new List<Salon>(salones);
    }

    public Salon? ObtenerSalonPorId(int id)
    {
        foreach (Salon s in salones)
        {
            if (s.Id == id)
            {
                return s;
            }
        }

        return null;
    }

    public List<TipoMenuBase> ObtenerMenusBase()
    {
        return new List<TipoMenuBase>(menusBase);
    }

    public TipoMenuBase? ObtenerMenuBasePorId(int id)
    {
        foreach (TipoMenuBase m in menusBase)
        {
            if (m.Id == id)
            {
                return m;
            }
        }

        return null;
    }

    public List<TipoMenuEspecial> ObtenerMenusEspeciales()
    {
        return new List<TipoMenuEspecial>(menusEspeciales);
    }

    public TipoMenuEspecial? ObtenerMenuEspecialPorId(int id)
    {
        foreach (TipoMenuEspecial m in menusEspeciales)
        {
            if (m.Id == id)
            {
                return m;
            }
        }

        return null;
    }

    /// <summary>Datos de ejemplo en pesos argentinos.</summary>
    private void CargarDatosDeEjemplo()
    {
        AgregarSalon(new Salon("Salón Los Aromos", 1800000m, 150));
        AgregarSalon(new Salon("Quinta La Arboleda", 2500000m, 250));
        AgregarSalon(new Salon("Salón Mirador", 1200000m, 80));

        AgregarMenuBase(new TipoMenuBase("Clásico", 28000m, 16000m));
        AgregarMenuBase(new TipoMenuBase("Parrilla argentina", 35000m, 19000m));
        AgregarMenuBase(new TipoMenuBase("Gourmet", 45000m, 25000m));

        AgregarMenuEspecial(new TipoMenuEspecial("Vegetariano", 30000m, 17000m));
        AgregarMenuEspecial(new TipoMenuEspecial("Celíaco", 33000m, 18500m));
        AgregarMenuEspecial(new TipoMenuEspecial("Diabético", 31000m, 17500m));
        AgregarMenuEspecial(new TipoMenuEspecial("Vegano", 32000m, 18000m));
    }

    private void AgregarSalon(Salon s)
    {
        s.AsignarId(salones.Count + 1);
        salones.Add(s);
    }

    private void AgregarMenuBase(TipoMenuBase m)
    {
        m.AsignarId(menusBase.Count + 1);
        menusBase.Add(m);
    }

    private void AgregarMenuEspecial(TipoMenuEspecial m)
    {
        m.AsignarId(menusEspeciales.Count + 1);
        menusEspeciales.Add(m);
    }
}
