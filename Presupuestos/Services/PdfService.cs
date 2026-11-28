using Presupuestos.Common;
using Presupuestos.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Presupuestos.Services;

public class PdfService : IPdfService
{
    private const string FormatoFecha = "dd/MM/yyyy";
    private const string FormatoHora = "HH:mm";

    private readonly string carpetaSalida;
    private readonly string nombreEmpresa;

    public PdfService(string carpetaSalida, string nombreEmpresa)
    {
        if (string.IsNullOrWhiteSpace(carpetaSalida))
        {
            throw new ArgumentException("La carpeta de salida del PDF es obligatoria.", nameof(carpetaSalida));
        }

        if (string.IsNullOrWhiteSpace(nombreEmpresa))
        {
            throw new ArgumentException("El nombre de la empresa es obligatorio.", nameof(nombreEmpresa));
        }

        QuestPDF.Settings.License = LicenseType.Community;

        this.carpetaSalida = carpetaSalida;
        this.nombreEmpresa = nombreEmpresa;
        Directory.CreateDirectory(carpetaSalida);
    }

    public string GenerarPdf(PresupuestoDto presupuesto)
    {
        ArgumentNullException.ThrowIfNull(presupuesto);

        // Número + fecha y hora de confección: la numeración en memoria se reinicia con la app
        // y así un PDF nuevo no pisa a uno anterior con el mismo número.
        string nombreArchivo = presupuesto.NumeroPresupuesto + "_"
            + presupuesto.FechaConfeccion.ToString("yyyyMMdd-HHmm") + ".pdf";
        string ruta = Path.Combine(carpetaSalida, nombreArchivo);

        Document documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(estilo => estilo.FontSize(10).FontColor(Paleta.Texto));

                page.Header().Element(encabezado => ComponerEncabezado(encabezado, presupuesto));
                page.Content().PaddingVertical(15).Element(contenido => ComponerContenido(contenido, presupuesto));

                page.Footer().AlignCenter().Text(texto =>
                {
                    texto.Span("Página ");
                    texto.CurrentPageNumber();
                    texto.Span(" de ");
                    texto.TotalPages();
                });
            });
        });

        documento.GeneratePdf(ruta);
        return ruta;
    }

    /// <summary>Empresa a la izquierda; "Presupuesto", número y fecha a la derecha; línea de color abajo.</summary>
    private void ComponerEncabezado(IContainer contenedor, PresupuestoDto presupuesto)
    {
        contenedor.Column(columna =>
        {
            columna.Item().Row(fila =>
            {
                fila.RelativeItem().AlignBottom().Text(nombreEmpresa).FontSize(20).Bold().FontColor(Paleta.Acento);

                fila.RelativeItem().AlignRight().Column(datos =>
                {
                    datos.Item().AlignRight().Text("Presupuesto").FontSize(16).Bold();
                    datos.Item().AlignRight().Text("N° " + presupuesto.NumeroPresupuesto).FontSize(12);
                    datos.Item().AlignRight()
                        .Text("Fecha de confección: " + presupuesto.FechaConfeccion.ToString(FormatoFecha));
                });
            });

            columna.Item().PaddingTop(8).LineHorizontal(2).LineColor(Paleta.Acento);
        });
    }

    private static void ComponerContenido(IContainer contenedor, PresupuestoDto presupuesto)
    {
        contenedor.Column(columna =>
        {
            columna.Spacing(15);

            columna.Item().Row(fila =>
            {
                fila.Spacing(15);
                fila.RelativeItem().Element(bloque => ComponerBloqueCliente(bloque, presupuesto));
                fila.RelativeItem().Element(bloque => ComponerBloqueEvento(bloque, presupuesto));
            });

            columna.Item().Element(tabla => ComponerTablaItems(tabla, presupuesto));

            columna.Item().AlignRight()
                .Border(1.5f).BorderColor(Paleta.Acento)
                .Background(Paleta.AcentoSuave)
                .PaddingVertical(8).PaddingHorizontal(14)
                .Text("Total: " + FormatoMoneda.Formatear(presupuesto.Total))
                .FontSize(14).Bold().FontColor(Paleta.Acento);
        });
    }

    private static void ComponerBloqueCliente(IContainer contenedor, PresupuestoDto presupuesto)
    {
        contenedor.Border(1).BorderColor(Paleta.Borde).Padding(10).Column(columna =>
        {
            columna.Spacing(3);
            columna.Item().Text("Cliente").FontSize(12).Bold().FontColor(Paleta.Acento);
            columna.Item().Text(presupuesto.NombreCliente);
            columna.Item().Text(presupuesto.EmailCliente);

            if (!string.IsNullOrWhiteSpace(presupuesto.TelefonoCliente))
            {
                columna.Item().Text("Tel.: " + presupuesto.TelefonoCliente);
            }
        });
    }

    private static void ComponerBloqueEvento(IContainer contenedor, PresupuestoDto presupuesto)
    {
        string horas = presupuesto.DuracionHoras == 1 ? " hora" : " horas";

        contenedor.Border(1).BorderColor(Paleta.Borde).Padding(10).Column(columna =>
        {
            columna.Spacing(3);
            columna.Item().Text("Evento").FontSize(12).Bold().FontColor(Paleta.Acento);
            columna.Item().Text("Salón: " + presupuesto.NombreSalon);
            columna.Item().Text("Fecha: " + presupuesto.FechaEvento.ToString(FormatoFecha));
            columna.Item().Text("Horario: " + presupuesto.HoraInicio.ToString(FormatoHora)
                + " a " + presupuesto.HoraFin.ToString(FormatoHora));
            columna.Item().Text("Duración: " + presupuesto.DuracionHoras + horas);
            columna.Item().Text("Adultos: " + presupuesto.CantidadAdultos);
            columna.Item().Text("Niños: " + presupuesto.CantidadNinos);
            columna.Item().Text("Total de invitados: " + presupuesto.TotalInvitados);
            columna.Item().Text("Estado: " + presupuesto.Estado);
        });
    }

    /// <summary>Encabezado con fondo de color, filas alternadas y montos a la derecha.</summary>
    private static void ComponerTablaItems(IContainer contenedor, PresupuestoDto presupuesto)
    {
        contenedor.Table(tabla =>
        {
            tabla.ColumnsDefinition(columnas =>
            {
                columnas.RelativeColumn(4);
                columnas.RelativeColumn(1.4f);
            });

            tabla.Header(encabezado =>
            {
                encabezado.Cell().Background(Paleta.Acento).Padding(6)
                    .Text("Descripción").Bold().FontColor(Paleta.Blanco);
                encabezado.Cell().Background(Paleta.Acento).Padding(6).AlignRight()
                    .Text("Subtotal").Bold().FontColor(Paleta.Blanco);
            });

            for (int i = 0; i < presupuesto.Items.Count; i++)
            {
                ItemDto item = presupuesto.Items[i];
                string fondo = i % 2 == 1 ? Paleta.FilaAlterna : Paleta.Blanco;

                tabla.Cell().Background(fondo).Padding(6).Text(item.Descripcion);
                tabla.Cell().Background(fondo).Padding(6).AlignRight().Text(FormatoMoneda.Formatear(item.Subtotal));
            }
        });
    }
}
