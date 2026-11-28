using Presupuestos.Common.Excepciones;

namespace Presupuestos.Models;

public class Evento
{
    public DateTime FechaEvento { get; private set; }
    public int DuracionHoras { get; private set; }
    public int CantidadAdultos { get; private set; }
    public int CantidadNinos { get; private set; }

    public Evento(DateTime fechaEvento, int duracionHoras, int cantidadAdultos, int cantidadNinos)
    {
        if (duracionHoras <= 0)
        {
            throw new NegocioException("La duración del evento debe ser de al menos una hora.");
        }

        ValidarCantidades(cantidadAdultos, cantidadNinos);

        FechaEvento = fechaEvento;
        DuracionHoras = duracionHoras;
        CantidadAdultos = cantidadAdultos;
        CantidadNinos = cantidadNinos;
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
