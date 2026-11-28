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
        dto.Estado = p.Estado.ToString();
        dto.NombreCliente = p.Cliente == null ? string.Empty : p.Cliente.NombreCompleto();
        dto.FechaEvento = p.Evento.FechaEvento;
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

    public static TipoInvitadoDto ATipoInvitadoDto(TipoInvitado tipo)
    {
        return tipo switch
        {
            TipoInvitado.Adulto => TipoInvitadoDto.Adulto,
            TipoInvitado.Nino => TipoInvitadoDto.Nino,
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de invitado desconocido.")
        };
    }
}
