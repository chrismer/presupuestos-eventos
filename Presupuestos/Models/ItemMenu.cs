using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

/// <summary>
/// Catering del evento: un menú base más los menús especiales pedidos. Los especiales se
/// descuentan del menú base por tipo de invitado: con 100 adultos y 5 adultos vegetarianos,
/// el menú base se cobra a 95 adultos.
/// </summary>
public class ItemMenu : ItemFacturable
{
    private readonly List<MenuEspecialSolicitado> menusEspeciales;

    /// <summary>Referencia al catálogo, sólo para el nombre.</summary>
    public TipoMenuBase MenuBase { get; private set; }

    /// <summary>Precio por adulto copiado del menú base al crear el ítem.</summary>
    public decimal PrecioAdulto { get; private set; }

    /// <summary>Precio por niño copiado del menú base al crear el ítem.</summary>
    public decimal PrecioNino { get; private set; }

    public IReadOnlyList<MenuEspecialSolicitado> MenusEspeciales
    {
        get { return menusEspeciales.AsReadOnly(); }
    }

    public ItemMenu(string tituloItem, TipoMenuBase menuBase)
        : base(tituloItem)
    {
        ArgumentNullException.ThrowIfNull(menuBase);

        MenuBase = menuBase;
        PrecioAdulto = menuBase.CostoPara(TipoInvitado.Adulto);
        PrecioNino = menuBase.CostoPara(TipoInvitado.Nino);
        menusEspeciales = new List<MenuEspecialSolicitado>();
    }

    public void AgregarMenuEspecial(MenuEspecialSolicitado m)
    {
        ArgumentNullException.ThrowIfNull(m);

        foreach (MenuEspecialSolicitado existente in menusEspeciales)
        {
            if (existente.Tipo == m.Tipo && existente.TipoInvitado == m.TipoInvitado)
            {
                throw new NegocioException(
                    "Ya se pidió el menú " + m.Tipo.Nombre + " para ese tipo de invitado. " +
                    "Quitalo y volvé a agregarlo con la cantidad total.");
            }
        }

        menusEspeciales.Add(m);
    }

    public void QuitarMenuEspecial(MenuEspecialSolicitado m)
    {
        ArgumentNullException.ThrowIfNull(m);

        if (!menusEspeciales.Remove(m))
        {
            throw new NegocioException("El menú especial que se quiere quitar no está en el ítem.");
        }
    }

    public override decimal CalcularSubtotal(Evento evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return CalcularSubtotalBase(evento) + CalcularSubtotalEspeciales();
    }

    public override string GenerarDescripcion()
    {
        string descripcion = TituloItem + ": " + MenuBase.Nombre;

        if (menusEspeciales.Count > 0)
        {
            List<string> detalles = new List<string>();
            foreach (MenuEspecialSolicitado m in menusEspeciales)
            {
                string tipo = m.TipoInvitado == TipoInvitado.Adulto ? "adultos" : "niños";
                detalles.Add(m.Cantidad + " " + m.Tipo.Nombre + " (" + tipo + ")");
            }

            descripcion += ". Incluye: " + string.Join(", ", detalles);
        }

        return descripcion;
    }

    private int ContarEspecialesAdultos()
    {
        return ContarEspeciales(TipoInvitado.Adulto);
    }

    private int ContarEspecialesNinos()
    {
        return ContarEspeciales(TipoInvitado.Nino);
    }

    private int ContarEspeciales(TipoInvitado tipoInvitado)
    {
        int total = 0;
        foreach (MenuEspecialSolicitado m in menusEspeciales)
        {
            if (m.TipoInvitado == tipoInvitado)
            {
                total += m.Cantidad;
            }
        }

        return total;
    }

    /// <summary>Menú base para los invitados que no pidieron especial.</summary>
    private decimal CalcularSubtotalBase(Evento evento)
    {
        int especialesAdultos = ContarEspecialesAdultos();
        int especialesNinos = ContarEspecialesNinos();

        if (especialesAdultos > evento.CantidadAdultos)
        {
            throw new NegocioException(
                "Hay más menús especiales para adultos (" + especialesAdultos +
                ") que adultos invitados (" + evento.CantidadAdultos + ").");
        }

        if (especialesNinos > evento.CantidadNinos)
        {
            throw new NegocioException(
                "Hay más menús especiales para niños (" + especialesNinos +
                ") que niños invitados (" + evento.CantidadNinos + ").");
        }

        int adultosMenuBase = evento.CantidadAdultos - especialesAdultos;
        int ninosMenuBase = evento.CantidadNinos - especialesNinos;

        return adultosMenuBase * PrecioAdulto + ninosMenuBase * PrecioNino;
    }

    private decimal CalcularSubtotalEspeciales()
    {
        decimal total = 0m;
        foreach (MenuEspecialSolicitado m in menusEspeciales)
        {
            total += m.CalcularSubtotal();
        }

        return total;
    }
}
