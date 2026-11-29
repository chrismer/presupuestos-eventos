using Presupuestos.Common;

namespace Presupuestos.Views.Utils;

/// <summary>Aspecto común de los formularios. Sólo controles estándar de WinForms.</summary>
public static class Tema
{
    private const string NombreFuente = "Segoe UI";
    private const float TamanioFuente = 10F;

    // Alto mínimo de fila en unidades lógicas (96 DPI). Se convierte con LogicalToDeviceUnits.
    private const int AltoMinimoFilaLogico = 28;

    // Títulos de columna con montos o cantidades: van alineados a la derecha.
    private static readonly HashSet<string> TitulosNumericos = new HashSet<string>
    {
        "Total", "Subtotal", "Monto", "Invitados", "Cantidad"
    };

    public static readonly Color ColorAcento = ColorTranslator.FromHtml(Paleta.Acento);
    public static readonly Color ColorAcentoSuave = ColorTranslator.FromHtml(Paleta.AcentoSuave);
    private static readonly Color ColorFilaAlterna = ColorTranslator.FromHtml(Paleta.FilaAlterna);
    private static readonly Color ColorBorde = ColorTranslator.FromHtml(Paleta.Borde);
    private static readonly Color ColorTexto = ColorTranslator.FromHtml(Paleta.Texto);
    private static readonly Color ColorBotonNeutro = Color.FromArgb(243, 244, 246);
    private static readonly Color ColorDeshabilitado = Color.FromArgb(229, 231, 235);
    private static readonly Color ColorTextoDeshabilitado = Color.FromArgb(156, 163, 175);

    /// <summary>Fuente, fondo, botones neutros y grillas de todo el formulario.</summary>
    public static void Aplicar(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);

        form.Font = new Font(NombreFuente, TamanioFuente);
        form.BackColor = Color.White;
        AplicarAControles(form.Controls);
    }

    /// <summary>
    /// Botón de la acción principal: color de acento y texto blanco cuando está habilitado,
    /// gris claro con texto gris cuando no.
    /// </summary>
    public static void AplicarBotonPrincipal(Button boton)
    {
        ArgumentNullException.ThrowIfNull(boton);

        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Font = new Font(NombreFuente, TamanioFuente, FontStyle.Bold);
        boton.Cursor = Cursors.Hand;

        PintarBotonPrincipal(boton);
        boton.EnabledChanged += BotonPrincipal_EnabledChanged;
    }

    private static void BotonPrincipal_EnabledChanged(object? sender, EventArgs e)
    {
        if (sender is Button boton)
        {
            PintarBotonPrincipal(boton);
        }
    }

    private static void PintarBotonPrincipal(Button boton)
    {
        if (boton.Enabled)
        {
            boton.BackColor = ColorAcento;
            boton.ForeColor = Color.White;
        }
        else
        {
            boton.BackColor = ColorDeshabilitado;
            boton.ForeColor = ColorTextoDeshabilitado;
        }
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

    /// <summary>
    /// Sólo cambia colores, fuentes y altos sobre los estilos que ya tiene la grilla: nunca los
    /// reemplaza, así se conservan la alineación y el formato de cada columna.
    /// </summary>
    private static void AplicarGrilla(DataGridView grilla)
    {
        grilla.BackgroundColor = Color.White;
        grilla.BorderStyle = BorderStyle.None;
        grilla.RowHeadersVisible = false;
        grilla.GridColor = ColorBorde;
        grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        // Altos que escalan con el DPI: el encabezado y las filas se ajustan a la fuente,
        // con un mínimo cómodo convertido a píxeles del monitor.
        grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grilla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grilla.RowTemplate.MinimumHeight = grilla.LogicalToDeviceUnits(AltoMinimoFilaLogico);

        grilla.EnableHeadersVisualStyles = false;
        grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grilla.ColumnHeadersDefaultCellStyle.BackColor = ColorAcentoSuave;
        grilla.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
        grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorAcentoSuave;
        grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorTexto;
        grilla.ColumnHeadersDefaultCellStyle.Font = new Font(NombreFuente, TamanioFuente, FontStyle.Bold);

        grilla.DefaultCellStyle.BackColor = Color.White;
        grilla.DefaultCellStyle.ForeColor = ColorTexto;
        grilla.DefaultCellStyle.SelectionBackColor = ColorAcento;
        grilla.DefaultCellStyle.SelectionForeColor = Color.White;
        grilla.AlternatingRowsDefaultCellStyle.BackColor = ColorFilaAlterna;

        AlinearColumnasNumericas(grilla);
    }

    /// <summary>
    /// Montos y cantidades a la derecha, en las celdas y en el título. Sólo cambia Alignment, así no
    /// pisa el resto del estilo de la columna ni el del encabezado.
    /// </summary>
    private static void AlinearColumnasNumericas(DataGridView grilla)
    {
        foreach (DataGridViewColumn columna in grilla.Columns)
        {
            if (TitulosNumericos.Contains(columna.HeaderText))
            {
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
}
