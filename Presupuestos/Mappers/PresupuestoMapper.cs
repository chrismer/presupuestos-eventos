using Presupuestos.Dtos;
using Presupuestos.Models;

namespace Presupuestos.Mappers;

/// <summary>
/// Traducción pura dominio ↔ DTO. No usa repositorios ni calcula: los totales se los pide al dominio.
/// La conversión de EventoInputDto a dominio la hace PresupuestoService.ArmarPresupuesto.
/// </summary>
public static class PresupuestoMapper
{
    public static PresupuestoDto ADto(Presupuesto p)
    {
        ArgumentNullException.ThrowIfNull(p);

        PresupuestoDto dto = new PresupuestoDto();
        dto.Id = p.Id;
        dto.NumeroPresupuesto = p.NumeroPresupuesto;
        dto.FechaConfeccion = p.FechaConfeccion;
        dto.Estado = p.Estado.ToString();
        dto.NombreCliente = p.Cliente == null ? string.Empty : p.Cliente.NombreCompleto();
        dto.EmailCliente = p.Cliente == null ? string.Empty : p.Cliente.Email;
        dto.TelefonoCliente = p.Cliente == null ? string.Empty : p.Cliente.Telefono;
        dto.NombreSalon = p.Evento.Salon.Nombre;
        dto.FechaEvento = p.Evento.FechaEvento;
        dto.HoraInicio = TimeOnly.FromDateTime(p.Evento.Inicio());
        dto.HoraFin = TimeOnly.FromDateTime(p.Evento.Fin());
        dto.DuracionHoras = p.Evento.DuracionHoras;
        dto.CantidadAdultos = p.Evento.CantidadAdultos;
        dto.CantidadNinos = p.Evento.CantidadNinos;
        dto.TotalInvitados = p.Evento.CalcularTotalInvitados();
        dto.Total = p.CalcularTotal();
        dto.RutaPdf = p.RutaPdf ?? string.Empty;

        foreach (IFacturable item in p.ObtenerItems())
        {
            dto.Items.Add(AItemDto(item, p.Evento));
        }

        return dto;
    }

    public static ItemDto AItemDto(IFacturable item, Evento evento)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(evento);

        ItemDto dto = new ItemDto();
        dto.Descripcion = item.GenerarDescripcion();
        dto.Subtotal = item.CalcularSubtotal(evento);
        return dto;
    }

    public static TipoInvitado ATipoInvitado(TipoInvitadoDto dto)
    {
        return dto switch
        {
            TipoInvitadoDto.Adulto => TipoInvitado.Adulto,
            TipoInvitadoDto.Nino => TipoInvitado.Nino,
            _ => throw new ArgumentOutOfRangeException(nameof(dto), dto, "Tipo de invitado desconocido.")
        };
    }
}
