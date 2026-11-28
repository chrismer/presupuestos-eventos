using Presupuestos.Common;
using Presupuestos.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Presupuestos.Services;

public class PdfService : IPdfService
{
    private readonly string carpetaSalida;

    public PdfService(string carpetaSalida)
    {
        if (string.IsNullOrWhiteSpace(carpetaSalida))
        {
            throw new ArgumentException("La carpeta de salida del PDF es obligatoria.", nameof(carpetaSalida));
        }

        QuestPDF.Settings.License = LicenseType.Community;

        this.carpetaSalida = carpetaSalida;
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
        string fechaConfeccion = presupuesto.FechaConfeccion.ToString("dd/MM/yyyy");
        string fechaEvento = presupuesto.FechaEvento.ToString("dd/MM/yyyy");

        Document documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(estilo => estilo.FontSize(11));

                page.Header().Column(columna =>
                {
                    columna.Item().Text("Presupuesto " + presupuesto.NumeroPresupuesto).FontSize(20).Bold();
                    columna.Item().Text("Fecha de confección: " + fechaConfeccion);
                });

                page.Content().PaddingVertical(1, Unit.Centimetre).Column(columna =>
                {
                    columna.Spacing(6);

                    columna.Item().Text("Cliente: " + presupuesto.NombreCliente);
                    columna.Item().Text("Fecha del evento: " + fechaEvento);
                    columna.Item().Text("Cantidad de invitados: " + presupuesto.TotalInvitados);

                    columna.Item().PaddingTop(10).Table(tabla =>
                    {
                        tabla.ColumnsDefinition(columnas =>
                        {
                            columnas.RelativeColumn(4);
                            columnas.RelativeColumn(1);
                        });

                        tabla.Header(encabezado =>
                        {
                            encabezado.Cell().BorderBottom(1).PaddingVertical(4).Text("Descripción").Bold();
                            encabezado.Cell().BorderBottom(1).PaddingVertical(4).AlignRight().Text("Subtotal").Bold();
                        });

                        foreach (ItemDto item in presupuesto.Items)
                        {
                            tabla.Cell().BorderBottom(0.5f).PaddingVertical(4).Text(item.Descripcion);
                            tabla.Cell().BorderBottom(0.5f).PaddingVertical(4).AlignRight()
                                .Text(FormatoMoneda.Formatear(item.Subtotal));
                        }
                    });

                    columna.Item().PaddingTop(10).AlignRight()
                        .Text("Total: " + FormatoMoneda.Formatear(presupuesto.Total)).FontSize(14).Bold();
                });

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
}
