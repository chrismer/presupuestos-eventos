using Presupuestos.Common;

namespace Presupuestos.Views.Utils;

/// <summary>Aspecto común de los formularios. Sólo controles estándar de WinForms.</summary>
public static class Tema
{
    private const string NombreFuente = "Segoe UI";
    private const float TamanioFuente = 10F;
    private const int AltoFila = 30;
    private const int AltoEncabezadoGrilla = 34;

    public static readonly Color ColorAcento = ColorTranslator.FromHtml(Paleta.Acento);
    public static readonly Color ColorAcentoSuave = ColorTranslator.FromHtml(Paleta.AcentoSuave);
    private static readonly Color ColorFilaAlterna = ColorTranslator.FromHtml(Paleta.FilaAlterna);
    private static readonly Color ColorBorde = ColorTranslator.FromHtml(Paleta.Borde);
    private static readonly Color ColorTexto = ColorTranslator.FromHtml(Paleta.Texto);
    private static readonly Color ColorBotonNeutro = Color.FromArgb(243, 244, 246);

    /// <summary>Fuente, fondo, botones neutros y grillas de todo el formulario.</summary>
    public static void Aplicar(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);

        form.Font = new Font(NombreFuente, TamanioFuente);
        form.BackColor = Color.White;
        AplicarAControles(form.Controls);
    }

    /// <summary>Botón de la acción principal: color de acento y texto blanco.</summary>
    public static void AplicarBotonPrincipal(Button boton)
    {
        ArgumentNullException.ThrowIfNull(boton);

        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.BackColor = ColorAcento;
        boton.ForeColor = Color.White;
        boton.Font = new Font(NombreFuente, TamanioFuente, FontStyle.Bold);
        boton.Cursor = Cursors.Hand;
    }

    /// <summary>Label del total: más grande y con el color de acento.</summary>
    public static void AplicarTotal(Label total)
    {
        ArgumentNullException.ThrowIfNull(total);

        total.Font = new Font(NombreFuente, 14F, FontStyle.Bold);
        total.ForeColor = ColorAcento;
    }

    /// <summary>Franja superior con el título del formulario.</summary>
    public static void AplicarEncabezado(Panel panel, Label titulo)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(titulo);

        panel.BackColor = ColorAcento;
        titulo.BackColor = ColorAcento;
        titulo.ForeColor = Color.White;
        titulo.Font = new Font(NombreFuente, 16F, FontStyle.Bold);
    }

    private static void AplicarAControles(Control.ControlCollection controles)
    {
        foreach (Control control in controles)
        {
            if (control is Button boton)
            {
                AplicarBotonNeutro(boton);
            }
            else if (control is DataGridView grilla)
            {
                AplicarGrilla(grilla);
            }

            AplicarAControles(control.Controls);
        }
    }

    private static void AplicarBotonNeutro(Button boton)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderColor = ColorBorde;
        boton.FlatAppearance.BorderSize = 1;
        boton.BackColor = ColorBotonNeutro;
        boton.ForeColor = ColorTexto;
        boton.Cursor = Cursors.Hand;
    }

    private static void AplicarGrilla(DataGridView grilla)
    {
        grilla.BackgroundColor = Color.White;
        grilla.BorderStyle = BorderStyle.None;
        grilla.RowHeadersVisible = false;
        grilla.GridColor = ColorBorde;
        grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        grilla.EnableHeadersVisualStyles = false;
        grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grilla.ColumnHeadersHeight = AltoEncabezadoGrilla;
        grilla.ColumnHeadersDefaultCellStyle.BackColor = ColorAcentoSuave;
        grilla.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
        grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorAcentoSuave;
        grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorTexto;
        grilla.ColumnHeadersDefaultCellStyle.Font = new Font(NombreFuente, TamanioFuente, FontStyle.Bold);

        grilla.DefaultCellStyle.BackColor = Color.White;
        grilla.DefaultCellStyle.ForeColor = ColorTexto;
        grilla.DefaultCellStyle.SelectionBackColor = ColorAcentoSuave;
        grilla.DefaultCellStyle.SelectionForeColor = ColorTexto;
        grilla.AlternatingRowsDefaultCellStyle.BackColor = ColorFilaAlterna;

        grilla.RowTemplate.Height = AltoFila;
    }
}
