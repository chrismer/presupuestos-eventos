using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

public class Evento
{
    public DateTime FechaEvento { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public int DuracionHoras { get; private set; }
    public int CantidadAdultos { get; private set; }
    public int CantidadNinos { get; private set; }

    /// <summary>Salón donde se hace el evento.</summary>
    public Salon Salon { get; private set; }

    public Evento(
        DateTime fechaEvento,
        TimeOnly horaInicio,
        int duracionHoras,
        int cantidadAdultos,
        int cantidadNinos,
        Salon salon)
    {
        ArgumentNullException.ThrowIfNull(salon);

        if (duracionHoras <= 0)
        {
            throw new NegocioException("La duración del evento debe ser de al menos una hora.");
        }

        ValidarCantidades(cantidadAdultos, cantidadNinos);

        FechaEvento = fechaEvento.Date;
        HoraInicio = horaInicio;
        DuracionHoras = duracionHoras;
        CantidadAdultos = cantidadAdultos;
        CantidadNinos = cantidadNinos;
        Salon = salon;
    }

    public void ActualizarInvitados(int nuevosAdultos, int nuevosNinos)
    {
        ValidarCantidades(nuevosAdultos, nuevosNinos);

        CantidadAdultos = nuevosAdultos;
        CantidadNinos = nuevosNinos;
    }

    public int CalcularTotalInvitados()
    {
        return CantidadAdultos + CantidadNinos;
    }

    public DateTime Inicio()
    {
        return FechaEvento.Add(HoraInicio.ToTimeSpan());
    }

    /// <summary>Inicio más la duración. Puede caer al día siguiente.</summary>
    public DateTime Fin()
    {
        return Inicio().AddHours(DuracionHoras);
    }

    /// <summary>True si es el mismo salón (por Id) y los horarios se pisan.</summary>
    public bool SeSuperponeCon(Evento otro)
    {
        ArgumentNullException.ThrowIfNull(otro);

        if (Salon.Id != otro.Salon.Id)
        {
            return false;
        }

        return Inicio() < otro.Fin() && otro.Inicio() < Fin();
    }

    private static void ValidarCantidades(int adultos, int ninos)
    {
        if (adultos < 0)
        {
            throw new NegocioException("La cantidad de adultos no puede ser negativa.");
        }

        if (ninos < 0)
        {
            throw new NegocioException("La cantidad de niños no puede ser negativa.");
        }
    }
}
