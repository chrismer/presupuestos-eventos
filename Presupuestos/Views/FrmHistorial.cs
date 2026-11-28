using Presupuestos.Common;
using Presupuestos.Common.Excepciones;
using Presupuestos.Controllers;
using Presupuestos.Dtos;
using Presupuestos.Views.Utils;

namespace Presupuestos.Views;

/// <summary>Lista de presupuestos guardados, con acceso a su PDF.</summary>
public partial class FrmHistorial : Form
{
    private readonly PresupuestoController controller;

    public FrmHistorial(PresupuestoController controller)
    {
        ArgumentNullException.ThrowIfNull(controller);

        InitializeComponent();
        Tema.Aplicar(this);

        this.controller = controller;
        dgvHistorial.AutoGenerateColumns = false;

        CargarGrilla();
    }

    private void CargarGrilla()
    {
        try
        {
            List<PresupuestoDto> historial = controller.ObtenerHistorial();
            dgvHistorial.DataSource = historial;
        }
        catch (NegocioException ex)
        {
            Mensajes.Error(ex.Message);
        }
    }

    private void dgvHistorial_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colTotal.Index && e.Value is decimal monto)
        {
            e.Value = FormatoMoneda.Formatear(monto);
            e.FormattingApplied = true;
        }
        else if (e.ColumnIndex == colHorario.Index
            && dgvHistorial.Rows[e.RowIndex].DataBoundItem is PresupuestoDto fila)
        {
            e.Value = fila.HoraInicio.ToString("HH:mm") + " a " + fila.HoraFin.ToString("HH:mm");
            e.FormattingApplied = true;
        }
    }

    private PresupuestoDto? ObtenerSeleccionado()
    {
        if (dgvHistorial.CurrentRow?.DataBoundItem is PresupuestoDto seleccionado)
        {
            return seleccionado;
        }

        Mensajes.Advertencia("Elegí un presupuesto de la lista.");
        return null;
    }

    private void btnAprobar_Click(object? sender, EventArgs e)
    {
        PresupuestoDto? seleccionado = ObtenerSeleccionado();
        if (seleccionado == null)
        {
            return;
        }

        try
        {
            controller.Aprobar(seleccionado.Id);
            CargarGrilla();
        }
        catch (NegocioException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }

    private void btnRechazar_Click(object? sender, EventArgs e)
    {
        PresupuestoDto? seleccionado = ObtenerSeleccionado();
        if (seleccionado == null)
        {
            return;
        }

        try
        {
            controller.Rechazar(seleccionado.Id);
            CargarGrilla();
        }
        catch (NegocioException ex)
        {
            Mensajes.Advertencia(ex.Message);
        }
    }

    private void btnAbrirPdf_Click(object? sender, EventArgs e)
    {
        PresupuestoDto? seleccionado = ObtenerSeleccionado();
        if (seleccionado == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(seleccionado.RutaPdf) || !File.Exists(seleccionado.RutaPdf))
        {
            Mensajes.Advertencia("No se encontró el PDF del presupuesto " + seleccionado.NumeroPresupuesto + ".");
            return;
        }

        Archivos.Abrir(seleccionado.RutaPdf);
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
