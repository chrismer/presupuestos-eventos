using Presupuestos.Common;
using Presupuestos.Common.Excepciones;
using Presupuestos.Controllers;
using Presupuestos.Dtos;
using Presupuestos.Views.Utils;

namespace Presupuestos.Views;

/// <summary>
/// Carga de un presupuesto. Lee los controles, arma un EventoInputDto, llama al controller
/// y muestra lo que vuelve. No calcula nada.
/// </summary>
public partial class FrmPresupuesto : Form
{
    private readonly PresupuestoController controller;
    private readonly List<MenuEspecialInputDto> menusEspeciales;
    private readonly List<ServicioInputDto> servicios;

    public FrmPresupuesto(PresupuestoController controller)
    {
        ArgumentNullException.ThrowIfNull(controller);

        InitializeComponent();
        Tema.Aplicar(this);
        Tema.AplicarEncabezado(pnlEncabezado, lblTitulo);
        Tema.AplicarBotonPrincipal(btnGuardar);
        Tema.AplicarTotal(lblTotal);

        this.controller = controller;
        menusEspeciales = new List<MenuEspecialInputDto>();
        servicios = new List<ServicioInputDto>();

        dgvItems.AutoGenerateColumns = false;
        dtpHoraInicio.Value = HoraInicioPorDefecto();

        CargarCatalogo();
        SuscribirRecalculo();
        LimpiarResultado();
    }

    private void CargarCatalogo()
    {
        CatalogoDto catalogo = controller.ObtenerCatalogo();

        cmbSalon.DisplayMember = nameof(SalonDto.Nombre);
        cmbSalon.DataSource = catalogo.Salones;
        cmbSalon.SelectedIndex = -1;

        cmbMenuBase.DisplayMember = nameof(MenuDto.Nombre);
        cmbMenuBase.DataSource = catalogo.MenusBase;
        cmbMenuBase.SelectedIndex = -1;

        cmbEspecial.DisplayMember = nameof(MenuDto.Nombre);
        cmbEspecial.DataSource = catalogo.MenusEspeciales;
        cmbEspecial.SelectedIndex = -1;

        cmbTipoInvitado.Items.Add(TipoInvitadoDto.Adulto);
        cmbTipoInvitado.Items.Add(TipoInvitadoDto.Nino);
        cmbTipoInvitado.SelectedIndex = 0;
    }

    /// <summary>Se suscribe después de cargar los combos, para no recalcular durante la carga.</summary>
    private void SuscribirRecalculo()
    {
        cmbSalon.SelectedIndexChanged += DatoDelEvento_Changed;
        cmbMenuBase.SelectedIndexChanged += DatoDelEvento_Changed;
        nudAdultos.ValueChanged += DatoDelEvento_Changed;
        nudNinos.ValueChanged += DatoDelEvento_Changed;
        nudDuracion.ValueChanged += DatoDelEvento_Changed;
        dtpFecha.ValueChanged += DatoDelEvento_Changed;
        dtpHoraInicio.ValueChanged += DatoDelEvento_Changed;
    }

    private static DateTime HoraInicioPorDefecto()
    {
        return DateTime.Today.AddHours(21);
    }

    private void DatoDelEvento_Changed(object? sender, EventArgs e)
    {
        Recalcular();
    }

    private void Recalcular()
    {
        bool faltanDatos = cmbSalon.SelectedItem == null
            || cmbMenuBase.SelectedItem == null
            || (nudAdultos.Value == 0 && nudNinos.Value == 0);

        if (faltanDatos)
        {
            LimpiarResultado();
            return;
        }

        try
        {
            PresupuestoDto resultado = controller.CalcularPresupuesto(ArmarInput());
            MostrarResultado(resultado);
        }
        catch (NegocioException ex)
        {
            LimpiarResultado();
            lblError.Text = ex.Message;
        }
    }

    private EventoInputDto ArmarInput()
    {
        EventoInputDto input = new EventoInputDto();
        input.NombreCliente = txtNombre.Text;
        input.ApellidoCliente = txtApellido.Text;
        input.EmailCliente = txtEmail.Text;
        input.TelefonoCliente = txtTelefono.Text;
        input.FechaEvento = dtpFecha.Value.Date;
        input.HoraInicio = TimeOnly.FromDateTime(dtpHoraInicio.Value);
        input.DuracionHoras = (int)nudDuracion.Value;
        input.CantidadAdultos = (int)nudAdultos.Value;
        input.CantidadNinos = (int)nudNinos.Value;
        input.SalonId = cmbSalon.SelectedItem is SalonDto salon ? salon.Id : 0;
        input.MenuBaseId = cmbMenuBase.SelectedItem is MenuDto menu ? menu.Id : 0;
        input.MenusEspeciales = new List<MenuEspecialInputDto>(menusEspeciales);
        input.ServiciosAdicionales = new List<ServicioInputDto>(servicios);
        return input;
    }

    private void MostrarResultado(PresupuestoDto resultado)
    {
        lblNumero.Text = "Presupuesto: " + resultado.NumeroPresupuesto;
        dgvItems.DataSource = resultado.Items;
        lblInvitados.Text = "Invitados: " + resultado.TotalInvitados;
        lblTotal.Text = "Total: " + FormatoMoneda.Formatear(resultado.Total);
        lblError.Text = string.Empty;
        btnGuardar.Enabled = true;
    }

    private void LimpiarResultado()
    {
        lblNumero.Text = "Presupuesto: -";
        dgvItems.DataSource = null;
        lblInvitados.Text = "Invitados: -";
        lblTotal.Text = "Total: -";
        lblError.Text = string.Empty;
        btnGuardar.Enabled = false;
    }

    private void dgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colSubtotal.Index && e.Value is decimal monto)
        {
            e.Value = FormatoMoneda.Formatear(monto);
            e.FormattingApplied = true;
        }
    }

    private void cmbTipoInvitado_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is TipoInvitadoDto tipo)
        {
            e.Value = TextoTipoInvitado(tipo);
        }
    }

    private static string TextoTipoInvitado(TipoInvitadoDto tipo)
    {
        return tipo == TipoInvitadoDto.Nino ? "Niño" : "Adulto";
    }

    private void btnAgregarEspecial_Click(object? sender, EventArgs e)
    {
        if (cmbEspecial.SelectedItem is not MenuDto especial)
        {
            Mensajes.Advertencia("Elegí un menú especial de la lista.");
            return;
        }

        TipoInvitadoDto tipo = cmbTipoInvitado.SelectedItem is TipoInvitadoDto elegido ? elegido : TipoInvitadoDto.Adulto;

        MenuEspecialInputDto pedido = new MenuEspecialInputDto();
        pedido.MenuEspecialId = especial.Id;
        pedido.TipoInvitado = tipo;
        pedido.Cantidad = (int)nudCantidadEspecial.Value;

        try
        {
            controller.ValidarMenuEspecial(pedido);
        }
        catch (NegocioException ex)
        {
            lblError.Text = ex.Message;
            return;
        }

        menusEspeciales.Add(pedido);
        dgvEspeciales.Rows.Add(especial.Nombre, TextoTipoInvitado(tipo), pedido.Cantidad);
        Recalcular();
    }

    private void btnQuitarEspecial_Click(object? sender, EventArgs e)
    {
        if (dgvEspeciales.CurrentRow == null)
        {
            Mensajes.Advertencia("Elegí el menú especial que querés quitar.");
            return;
        }

        int indice = dgvEspeciales.CurrentRow.Index;
        menusEspeciales.RemoveAt(indice);
        dgvEspeciales.Rows.RemoveAt(indice);
        Recalcular();
    }

    private void btnAgregarServicio_Click(object? sender, EventArgs e)
    {
        ServicioInputDto servicio = new ServicioInputDto();
        servicio.Descripcion = txtServicioDescripcion.Text;
        servicio.Monto = nudServicioMonto.Value;

        try
        {
            controller.ValidarServicio(servicio);
        }
        catch (NegocioException ex)
        {
            lblError.Text = ex.Message;
            return;
        }

        servicios.Add(servicio);
        dgvServicios.Rows.Add(servicio.Descripcion, FormatoMoneda.Formatear(servicio.Monto));
        txtServicioDescripcion.Clear();
        nudServicioMonto.Value = nudServicioMonto.Minimum;
        Recalcular();
    }

    private void btnQuitarServicio_Click(object? sender, EventArgs e)
    {
        if (dgvServicios.CurrentRow == null)
        {
            Mensajes.Advertencia("Elegí el servicio que querés quitar.");
            return;
        }

        int indice = dgvServicios.CurrentRow.Index;
        servicios.RemoveAt(indice);
        dgvServicios.Rows.RemoveAt(indice);
        Recalcular();
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        PresupuestoDto guardado;
        try
        {
            guardado = controller.GuardarPresupuesto(ArmarInput());
        }
        catch (NegocioException ex)
        {
            Mensajes.Advertencia(ex.Message);
            return;
        }

        bool abrir = Mensajes.Confirmar(
            "Se guardó el presupuesto " + guardado.NumeroPresupuesto + ".\n\n¿Querés abrir el PDF?");
        if (abrir)
        {
            Archivos.Abrir(guardado.RutaPdf);
        }

        LimpiarFormulario();
    }

    private void btnHistorial_Click(object? sender, EventArgs e)
    {
        using (FrmHistorial historial = new FrmHistorial(controller))
        {
            historial.ShowDialog(this);
        }
    }

    private void LimpiarFormulario()
    {
        txtNombre.Clear();
        txtApellido.Clear();
        txtEmail.Clear();
        txtTelefono.Clear();
        txtServicioDescripcion.Clear();
        nudServicioMonto.Value = nudServicioMonto.Minimum;
        nudCantidadEspecial.Value = nudCantidadEspecial.Minimum;

        menusEspeciales.Clear();
        servicios.Clear();
        dgvEspeciales.Rows.Clear();
        dgvServicios.Rows.Clear();

        // Al cambiar estos controles se dispara Recalcular, que termina limpiando el resultado.
        cmbSalon.SelectedIndex = -1;
        cmbMenuBase.SelectedIndex = -1;
        cmbEspecial.SelectedIndex = -1;
        nudAdultos.Value = 0;
        nudNinos.Value = 0;
        nudDuracion.Value = 4;
        dtpFecha.Value = DateTime.Today;
        dtpHoraInicio.Value = HoraInicioPorDefecto();

        LimpiarResultado();
        txtNombre.Focus();
    }
}
