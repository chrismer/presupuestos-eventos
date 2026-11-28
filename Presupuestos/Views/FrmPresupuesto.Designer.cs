namespace Presupuestos.Views;

partial class FrmPresupuesto
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle estiloMontoServicio = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloSubtotal = new DataGridViewCellStyle();
        pnlEncabezado = new Panel();
        lblTitulo = new Label();
        grpCliente = new GroupBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblApellido = new Label();
        txtApellido = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        grpEvento = new GroupBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblHoraInicio = new Label();
        dtpHoraInicio = new DateTimePicker();
        lblDuracion = new Label();
        nudDuracion = new NumericUpDown();
        lblAdultos = new Label();
        nudAdultos = new NumericUpDown();
        lblNinos = new Label();
        nudNinos = new NumericUpDown();
        grpSalonMenu = new GroupBox();
        lblSalon = new Label();
        cmbSalon = new ComboBox();
        lblMenuBase = new Label();
        cmbMenuBase = new ComboBox();
        grpEspeciales = new GroupBox();
        cmbEspecial = new ComboBox();
        cmbTipoInvitado = new ComboBox();
        nudCantidadEspecial = new NumericUpDown();
        btnAgregarEspecial = new Button();
        dgvEspeciales = new DataGridView();
        colEspecialNombre = new DataGridViewTextBoxColumn();
        colEspecialTipo = new DataGridViewTextBoxColumn();
        colEspecialCantidad = new DataGridViewTextBoxColumn();
        btnQuitarEspecial = new Button();
        grpServicios = new GroupBox();
        lblServicioDescripcion = new Label();
        txtServicioDescripcion = new TextBox();
        lblServicioMonto = new Label();
        nudServicioMonto = new NumericUpDown();
        btnAgregarServicio = new Button();
        dgvServicios = new DataGridView();
        colServicioDescripcion = new DataGridViewTextBoxColumn();
        colServicioMonto = new DataGridViewTextBoxColumn();
        btnQuitarServicio = new Button();
        grpResultado = new GroupBox();
        lblNumero = new Label();
        dgvItems = new DataGridView();
        colDescripcion = new DataGridViewTextBoxColumn();
        colSubtotal = new DataGridViewTextBoxColumn();
        lblInvitados = new Label();
        lblTotal = new Label();
        lblError = new Label();
        btnHistorial = new Button();
        btnGuardar = new Button();
        pnlEncabezado.SuspendLayout();
        grpCliente.SuspendLayout();
        grpEvento.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudDuracion).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudAdultos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudNinos).BeginInit();
        grpSalonMenu.SuspendLayout();
        grpEspeciales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidadEspecial).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvEspeciales).BeginInit();
        grpServicios.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudServicioMonto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
        grpResultado.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        SuspendLayout();
        //
        // pnlEncabezado
        //
        pnlEncabezado.Controls.Add(lblTitulo);
        pnlEncabezado.Dock = DockStyle.Top;
        pnlEncabezado.Location = new Point(0, 0);
        pnlEncabezado.Name = "pnlEncabezado";
        pnlEncabezado.Size = new Size(896, 56);
        pnlEncabezado.TabIndex = 8;
        //
        // lblTitulo
        //
        lblTitulo.AutoSize = true;
        lblTitulo.Location = new Point(12, 12);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Text = "Nuevo presupuesto";
        //
        // grpCliente
        //
        grpCliente.Controls.Add(lblNombre);
        grpCliente.Controls.Add(txtNombre);
        grpCliente.Controls.Add(lblApellido);
        grpCliente.Controls.Add(txtApellido);
        grpCliente.Controls.Add(lblEmail);
        grpCliente.Controls.Add(txtEmail);
        grpCliente.Controls.Add(lblTelefono);
        grpCliente.Controls.Add(txtTelefono);
        grpCliente.Location = new Point(12, 68);
        grpCliente.Name = "grpCliente";
        grpCliente.Size = new Size(420, 150);
        grpCliente.TabIndex = 0;
        grpCliente.TabStop = false;
        grpCliente.Text = "Cliente";
        //
        // lblNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(10, 28);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre";
        //
        // txtNombre
        //
        txtNombre.Location = new Point(90, 25);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(315, 23);
        txtNombre.TabIndex = 0;
        //
        // lblApellido
        //
        lblApellido.AutoSize = true;
        lblApellido.Location = new Point(10, 58);
        lblApellido.Name = "lblApellido";
        lblApellido.Text = "Apellido";
        //
        // txtApellido
        //
        txtApellido.Location = new Point(90, 55);
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(315, 23);
        txtApellido.TabIndex = 1;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(10, 88);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Email";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(90, 85);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(315, 23);
        txtEmail.TabIndex = 2;
        //
        // lblTelefono
        //
        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(10, 118);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Text = "Teléfono";
        //
        // txtTelefono
        //
        txtTelefono.Location = new Point(90, 115);
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(315, 23);
        txtTelefono.TabIndex = 3;
        //
        // grpEvento
        //
        grpEvento.Controls.Add(lblFecha);
        grpEvento.Controls.Add(dtpFecha);
        grpEvento.Controls.Add(lblHoraInicio);
        grpEvento.Controls.Add(dtpHoraInicio);
        grpEvento.Controls.Add(lblDuracion);
        grpEvento.Controls.Add(nudDuracion);
        grpEvento.Controls.Add(lblAdultos);
        grpEvento.Controls.Add(nudAdultos);
        grpEvento.Controls.Add(lblNinos);
        grpEvento.Controls.Add(nudNinos);
        grpEvento.Location = new Point(12, 226);
        grpEvento.Name = "grpEvento";
        grpEvento.Size = new Size(420, 120);
        grpEvento.TabIndex = 1;
        grpEvento.TabStop = false;
        grpEvento.Text = "Evento";
        //
        // lblFecha
        //
        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(10, 28);
        lblFecha.Name = "lblFecha";
        lblFecha.Text = "Fecha";
        //
        // dtpFecha
        //
        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.Location = new Point(90, 25);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(130, 23);
        dtpFecha.TabIndex = 0;
        //
        // lblHoraInicio
        //
        lblHoraInicio.AutoSize = true;
        lblHoraInicio.Location = new Point(235, 28);
        lblHoraInicio.Name = "lblHoraInicio";
        lblHoraInicio.Text = "Inicio";
        //
        // dtpHoraInicio
        //
        dtpHoraInicio.CustomFormat = "HH:mm";
        dtpHoraInicio.Format = DateTimePickerFormat.Custom;
        dtpHoraInicio.Location = new Point(285, 25);
        dtpHoraInicio.Name = "dtpHoraInicio";
        dtpHoraInicio.ShowUpDown = true;
        dtpHoraInicio.Size = new Size(80, 23);
        dtpHoraInicio.TabIndex = 4;
        //
        // lblDuracion
        //
        lblDuracion.AutoSize = true;
        lblDuracion.Location = new Point(10, 58);
        lblDuracion.Name = "lblDuracion";
        lblDuracion.Text = "Horas";
        //
        // nudDuracion
        //
        nudDuracion.Location = new Point(90, 55);
        nudDuracion.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
        nudDuracion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudDuracion.Name = "nudDuracion";
        nudDuracion.Size = new Size(80, 23);
        nudDuracion.TabIndex = 1;
        nudDuracion.Value = new decimal(new int[] { 4, 0, 0, 0 });
        //
        // lblAdultos
        //
        lblAdultos.AutoSize = true;
        lblAdultos.Location = new Point(10, 88);
        lblAdultos.Name = "lblAdultos";
        lblAdultos.Text = "Adultos";
        //
        // nudAdultos
        //
        nudAdultos.Location = new Point(90, 85);
        nudAdultos.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudAdultos.Name = "nudAdultos";
        nudAdultos.Size = new Size(80, 23);
        nudAdultos.TabIndex = 2;
        //
        // lblNinos
        //
        lblNinos.AutoSize = true;
        lblNinos.Location = new Point(200, 88);
        lblNinos.Name = "lblNinos";
        lblNinos.Text = "Niños";
        //
        // nudNinos
        //
        nudNinos.Location = new Point(255, 85);
        nudNinos.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudNinos.Name = "nudNinos";
        nudNinos.Size = new Size(80, 23);
        nudNinos.TabIndex = 3;
        //
        // grpSalonMenu
        //
        grpSalonMenu.Controls.Add(lblSalon);
        grpSalonMenu.Controls.Add(cmbSalon);
        grpSalonMenu.Controls.Add(lblMenuBase);
        grpSalonMenu.Controls.Add(cmbMenuBase);
        grpSalonMenu.Location = new Point(12, 354);
        grpSalonMenu.Name = "grpSalonMenu";
        grpSalonMenu.Size = new Size(420, 90);
        grpSalonMenu.TabIndex = 2;
        grpSalonMenu.TabStop = false;
        grpSalonMenu.Text = "Salón y menú";
        //
        // lblSalon
        //
        lblSalon.AutoSize = true;
        lblSalon.Location = new Point(10, 28);
        lblSalon.Name = "lblSalon";
        lblSalon.Text = "Salón";
        //
        // cmbSalon
        //
        cmbSalon.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSalon.Location = new Point(90, 25);
        cmbSalon.Name = "cmbSalon";
        cmbSalon.Size = new Size(315, 23);
        cmbSalon.TabIndex = 0;
        //
        // lblMenuBase
        //
        lblMenuBase.AutoSize = true;
        lblMenuBase.Location = new Point(10, 58);
        lblMenuBase.Name = "lblMenuBase";
        lblMenuBase.Text = "Menú base";
        //
        // cmbMenuBase
        //
        cmbMenuBase.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMenuBase.Location = new Point(90, 55);
        cmbMenuBase.Name = "cmbMenuBase";
        cmbMenuBase.Size = new Size(315, 23);
        cmbMenuBase.TabIndex = 1;
        //
        // grpEspeciales
        //
        grpEspeciales.Controls.Add(cmbEspecial);
        grpEspeciales.Controls.Add(cmbTipoInvitado);
        grpEspeciales.Controls.Add(nudCantidadEspecial);
        grpEspeciales.Controls.Add(btnAgregarEspecial);
        grpEspeciales.Controls.Add(dgvEspeciales);
        grpEspeciales.Controls.Add(btnQuitarEspecial);
        grpEspeciales.Location = new Point(12, 452);
        grpEspeciales.Name = "grpEspeciales";
        grpEspeciales.Size = new Size(420, 204);
        grpEspeciales.TabIndex = 3;
        grpEspeciales.TabStop = false;
        grpEspeciales.Text = "Menús especiales";
        //
        // cmbEspecial
        //
        cmbEspecial.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEspecial.Location = new Point(10, 25);
        cmbEspecial.Name = "cmbEspecial";
        cmbEspecial.Size = new Size(160, 23);
        cmbEspecial.TabIndex = 0;
        //
        // cmbTipoInvitado
        //
        cmbTipoInvitado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoInvitado.FormattingEnabled = true;
        cmbTipoInvitado.Location = new Point(178, 25);
        cmbTipoInvitado.Name = "cmbTipoInvitado";
        cmbTipoInvitado.Size = new Size(90, 23);
        cmbTipoInvitado.TabIndex = 1;
        cmbTipoInvitado.Format += cmbTipoInvitado_Format;
        //
        // nudCantidadEspecial
        //
        nudCantidadEspecial.Location = new Point(276, 25);
        nudCantidadEspecial.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudCantidadEspecial.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCantidadEspecial.Name = "nudCantidadEspecial";
        nudCantidadEspecial.Size = new Size(60, 23);
        nudCantidadEspecial.TabIndex = 2;
        nudCantidadEspecial.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnAgregarEspecial
        //
        btnAgregarEspecial.Location = new Point(344, 24);
        btnAgregarEspecial.Name = "btnAgregarEspecial";
        btnAgregarEspecial.Size = new Size(66, 25);
        btnAgregarEspecial.TabIndex = 3;
        btnAgregarEspecial.Text = "Agregar";
        btnAgregarEspecial.UseVisualStyleBackColor = true;
        btnAgregarEspecial.Click += btnAgregarEspecial_Click;
        //
        // dgvEspeciales
        //
        dgvEspeciales.AllowUserToAddRows = false;
        dgvEspeciales.AllowUserToDeleteRows = false;
        dgvEspeciales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEspeciales.Columns.AddRange(new DataGridViewColumn[] { colEspecialNombre, colEspecialTipo, colEspecialCantidad });
        dgvEspeciales.Location = new Point(10, 57);
        dgvEspeciales.MultiSelect = false;
        dgvEspeciales.Name = "dgvEspeciales";
        dgvEspeciales.ReadOnly = true;
        dgvEspeciales.RowHeadersVisible = false;
        dgvEspeciales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEspeciales.Size = new Size(400, 105);
        dgvEspeciales.TabIndex = 4;
        //
        // colEspecialNombre
        //
        colEspecialNombre.FillWeight = 50F;
        colEspecialNombre.HeaderText = "Menú";
        colEspecialNombre.Name = "colEspecialNombre";
        colEspecialNombre.ReadOnly = true;
        //
        // colEspecialTipo
        //
        colEspecialTipo.FillWeight = 25F;
        colEspecialTipo.HeaderText = "Invitado";
        colEspecialTipo.Name = "colEspecialTipo";
        colEspecialTipo.ReadOnly = true;
        //
        // colEspecialCantidad
        //
        colEspecialCantidad.FillWeight = 25F;
        colEspecialCantidad.HeaderText = "Cantidad";
        colEspecialCantidad.Name = "colEspecialCantidad";
        colEspecialCantidad.ReadOnly = true;
        //
        // btnQuitarEspecial
        //
        btnQuitarEspecial.Location = new Point(10, 168);
        btnQuitarEspecial.Name = "btnQuitarEspecial";
        btnQuitarEspecial.Size = new Size(100, 25);
        btnQuitarEspecial.TabIndex = 5;
        btnQuitarEspecial.Text = "Quitar";
        btnQuitarEspecial.UseVisualStyleBackColor = true;
        btnQuitarEspecial.Click += btnQuitarEspecial_Click;
        //
        // grpServicios
        //
        grpServicios.Controls.Add(lblServicioDescripcion);
        grpServicios.Controls.Add(txtServicioDescripcion);
        grpServicios.Controls.Add(lblServicioMonto);
        grpServicios.Controls.Add(nudServicioMonto);
        grpServicios.Controls.Add(btnAgregarServicio);
        grpServicios.Controls.Add(dgvServicios);
        grpServicios.Controls.Add(btnQuitarServicio);
        grpServicios.Location = new Point(444, 68);
        grpServicios.Name = "grpServicios";
        grpServicios.Size = new Size(440, 230);
        grpServicios.TabIndex = 4;
        grpServicios.TabStop = false;
        grpServicios.Text = "Servicios adicionales";
        //
        // lblServicioDescripcion
        //
        lblServicioDescripcion.AutoSize = true;
        lblServicioDescripcion.Location = new Point(10, 28);
        lblServicioDescripcion.Name = "lblServicioDescripcion";
        lblServicioDescripcion.Text = "Detalle";
        //
        // txtServicioDescripcion
        //
        txtServicioDescripcion.Location = new Point(70, 25);
        txtServicioDescripcion.Name = "txtServicioDescripcion";
        txtServicioDescripcion.Size = new Size(355, 23);
        txtServicioDescripcion.TabIndex = 0;
        //
        // lblServicioMonto
        //
        lblServicioMonto.AutoSize = true;
        lblServicioMonto.Location = new Point(10, 58);
        lblServicioMonto.Name = "lblServicioMonto";
        lblServicioMonto.Text = "Monto";
        //
        // nudServicioMonto
        //
        nudServicioMonto.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        nudServicioMonto.Location = new Point(70, 55);
        nudServicioMonto.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        nudServicioMonto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudServicioMonto.Name = "nudServicioMonto";
        nudServicioMonto.Size = new Size(150, 23);
        nudServicioMonto.TabIndex = 1;
        nudServicioMonto.ThousandsSeparator = true;
        nudServicioMonto.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnAgregarServicio
        //
        btnAgregarServicio.Location = new Point(230, 54);
        btnAgregarServicio.Name = "btnAgregarServicio";
        btnAgregarServicio.Size = new Size(80, 25);
        btnAgregarServicio.TabIndex = 2;
        btnAgregarServicio.Text = "Agregar";
        btnAgregarServicio.UseVisualStyleBackColor = true;
        btnAgregarServicio.Click += btnAgregarServicio_Click;
        //
        // dgvServicios
        //
        dgvServicios.AllowUserToAddRows = false;
        dgvServicios.AllowUserToDeleteRows = false;
        dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvServicios.Columns.AddRange(new DataGridViewColumn[] { colServicioDescripcion, colServicioMonto });
        dgvServicios.Location = new Point(10, 87);
        dgvServicios.MultiSelect = false;
        dgvServicios.Name = "dgvServicios";
        dgvServicios.ReadOnly = true;
        dgvServicios.RowHeadersVisible = false;
        dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvServicios.Size = new Size(420, 105);
        dgvServicios.TabIndex = 3;
        //
        // colServicioDescripcion
        //
        colServicioDescripcion.FillWeight = 65F;
        colServicioDescripcion.HeaderText = "Detalle";
        colServicioDescripcion.Name = "colServicioDescripcion";
        colServicioDescripcion.ReadOnly = true;
        //
        // colServicioMonto
        //
        estiloMontoServicio.Alignment = DataGridViewContentAlignment.MiddleRight;
        colServicioMonto.DefaultCellStyle = estiloMontoServicio;
        colServicioMonto.FillWeight = 35F;
        colServicioMonto.HeaderText = "Monto";
        colServicioMonto.Name = "colServicioMonto";
        colServicioMonto.ReadOnly = true;
        //
        // btnQuitarServicio
        //
        btnQuitarServicio.Location = new Point(10, 198);
        btnQuitarServicio.Name = "btnQuitarServicio";
        btnQuitarServicio.Size = new Size(100, 25);
        btnQuitarServicio.TabIndex = 4;
        btnQuitarServicio.Text = "Quitar";
        btnQuitarServicio.UseVisualStyleBackColor = true;
        btnQuitarServicio.Click += btnQuitarServicio_Click;
        //
        // grpResultado
        //
        grpResultado.Controls.Add(lblNumero);
        grpResultado.Controls.Add(dgvItems);
        grpResultado.Controls.Add(lblInvitados);
        grpResultado.Controls.Add(lblTotal);
        grpResultado.Controls.Add(lblError);
        grpResultado.Location = new Point(444, 306);
        grpResultado.Name = "grpResultado";
        grpResultado.Size = new Size(440, 350);
        grpResultado.TabIndex = 5;
        grpResultado.TabStop = false;
        grpResultado.Text = "Resultado";
        //
        // lblNumero
        //
        lblNumero.AutoSize = true;
        lblNumero.Location = new Point(10, 25);
        lblNumero.Name = "lblNumero";
        lblNumero.Text = "Presupuesto: -";
        //
        // dgvItems
        //
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.Columns.AddRange(new DataGridViewColumn[] { colDescripcion, colSubtotal });
        dgvItems.Location = new Point(10, 48);
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(420, 200);
        dgvItems.TabIndex = 0;
        dgvItems.CellFormatting += dgvItems_CellFormatting;
        //
        // colDescripcion
        //
        colDescripcion.DataPropertyName = "Descripcion";
        colDescripcion.FillWeight = 70F;
        colDescripcion.HeaderText = "Descripción";
        colDescripcion.Name = "colDescripcion";
        colDescripcion.ReadOnly = true;
        //
        // colSubtotal
        //
        colSubtotal.DataPropertyName = "Subtotal";
        estiloSubtotal.Alignment = DataGridViewContentAlignment.MiddleRight;
        colSubtotal.DefaultCellStyle = estiloSubtotal;
        colSubtotal.FillWeight = 30F;
        colSubtotal.HeaderText = "Subtotal";
        colSubtotal.Name = "colSubtotal";
        colSubtotal.ReadOnly = true;
        //
        // lblInvitados
        //
        lblInvitados.AutoSize = true;
        lblInvitados.Location = new Point(10, 258);
        lblInvitados.Name = "lblInvitados";
        lblInvitados.Text = "Invitados: -";
        //
        // lblTotal
        //
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTotal.Location = new Point(10, 280);
        lblTotal.Name = "lblTotal";
        lblTotal.Text = "Total: -";
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(10, 308);
        lblError.Name = "lblError";
        lblError.Size = new Size(420, 36);
        //
        // btnHistorial
        //
        btnHistorial.Location = new Point(444, 666);
        btnHistorial.Name = "btnHistorial";
        btnHistorial.Size = new Size(140, 32);
        btnHistorial.TabIndex = 6;
        btnHistorial.Text = "Historial";
        btnHistorial.UseVisualStyleBackColor = true;
        btnHistorial.Click += btnHistorial_Click;
        //
        // btnGuardar
        //
        btnGuardar.Enabled = false;
        btnGuardar.Location = new Point(744, 666);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(140, 32);
        btnGuardar.TabIndex = 7;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        //
        // FrmPresupuesto
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(896, 710);
        Controls.Add(pnlEncabezado);
        Controls.Add(grpCliente);
        Controls.Add(grpEvento);
        Controls.Add(grpSalonMenu);
        Controls.Add(grpEspeciales);
        Controls.Add(grpServicios);
        Controls.Add(grpResultado);
        Controls.Add(btnHistorial);
        Controls.Add(btnGuardar);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FrmPresupuesto";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Nuevo presupuesto";
        pnlEncabezado.ResumeLayout(false);
        pnlEncabezado.PerformLayout();
        grpCliente.ResumeLayout(false);
        grpCliente.PerformLayout();
        grpEvento.ResumeLayout(false);
        grpEvento.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudDuracion).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudAdultos).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudNinos).EndInit();
        grpSalonMenu.ResumeLayout(false);
        grpSalonMenu.PerformLayout();
        grpEspeciales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudCantidadEspecial).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvEspeciales).EndInit();
        grpServicios.ResumeLayout(false);
        grpServicios.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudServicioMonto).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
        grpResultado.ResumeLayout(false);
        grpResultado.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlEncabezado;
    private Label lblTitulo;
    private GroupBox grpCliente;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblApellido;
    private TextBox txtApellido;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblTelefono;
    private TextBox txtTelefono;
    private GroupBox grpEvento;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblHoraInicio;
    private DateTimePicker dtpHoraInicio;
    private Label lblDuracion;
    private NumericUpDown nudDuracion;
    private Label lblAdultos;
    private NumericUpDown nudAdultos;
    private Label lblNinos;
    private NumericUpDown nudNinos;
    private GroupBox grpSalonMenu;
    private Label lblSalon;
    private ComboBox cmbSalon;
    private Label lblMenuBase;
    private ComboBox cmbMenuBase;
    private GroupBox grpEspeciales;
    private ComboBox cmbEspecial;
    private ComboBox cmbTipoInvitado;
    private NumericUpDown nudCantidadEspecial;
    private Button btnAgregarEspecial;
    private DataGridView dgvEspeciales;
    private DataGridViewTextBoxColumn colEspecialNombre;
    private DataGridViewTextBoxColumn colEspecialTipo;
    private DataGridViewTextBoxColumn colEspecialCantidad;
    private Button btnQuitarEspecial;
    private GroupBox grpServicios;
    private Label lblServicioDescripcion;
    private TextBox txtServicioDescripcion;
    private Label lblServicioMonto;
    private NumericUpDown nudServicioMonto;
    private Button btnAgregarServicio;
    private DataGridView dgvServicios;
    private DataGridViewTextBoxColumn colServicioDescripcion;
    private DataGridViewTextBoxColumn colServicioMonto;
    private Button btnQuitarServicio;
    private GroupBox grpResultado;
    private Label lblNumero;
    private DataGridView dgvItems;
    private DataGridViewTextBoxColumn colDescripcion;
    private DataGridViewTextBoxColumn colSubtotal;
    private Label lblInvitados;
    private Label lblTotal;
    private Label lblError;
    private Button btnHistorial;
    private Button btnGuardar;
}
