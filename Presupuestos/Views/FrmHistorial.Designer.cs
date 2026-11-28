namespace Presupuestos.Views;

partial class FrmHistorial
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
        DataGridViewCellStyle estiloFechaConfeccion = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloFechaEvento = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloInvitados = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloTotal = new DataGridViewCellStyle();
        dgvHistorial = new DataGridView();
        colNumero = new DataGridViewTextBoxColumn();
        colFechaConfeccion = new DataGridViewTextBoxColumn();
        colCliente = new DataGridViewTextBoxColumn();
        colFechaEvento = new DataGridViewTextBoxColumn();
        colHorario = new DataGridViewTextBoxColumn();
        colInvitados = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        colEstado = new DataGridViewTextBoxColumn();
        btnAbrirPdf = new Button();
        btnAprobar = new Button();
        btnRechazar = new Button();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
        SuspendLayout();
        //
        // dgvHistorial
        //
        dgvHistorial.AllowUserToAddRows = false;
        dgvHistorial.AllowUserToDeleteRows = false;
        dgvHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistorial.Columns.AddRange(new DataGridViewColumn[] { colNumero, colFechaConfeccion, colCliente, colFechaEvento, colHorario, colInvitados, colTotal, colEstado });
        dgvHistorial.Location = new Point(12, 12);
        dgvHistorial.MultiSelect = false;
        dgvHistorial.Name = "dgvHistorial";
        dgvHistorial.ReadOnly = true;
        dgvHistorial.RowHeadersVisible = false;
        dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistorial.Size = new Size(936, 380);
        dgvHistorial.TabIndex = 0;
        dgvHistorial.CellFormatting += dgvHistorial_CellFormatting;
        //
        // colNumero
        //
        colNumero.DataPropertyName = "NumeroPresupuesto";
        colNumero.FillWeight = 12F;
        colNumero.HeaderText = "Número";
        colNumero.Name = "colNumero";
        colNumero.ReadOnly = true;
        //
        // colFechaConfeccion
        //
        colFechaConfeccion.DataPropertyName = "FechaConfeccion";
        estiloFechaConfeccion.Format = "dd/MM/yyyy";
        colFechaConfeccion.DefaultCellStyle = estiloFechaConfeccion;
        colFechaConfeccion.FillWeight = 15F;
        colFechaConfeccion.HeaderText = "Confección";
        colFechaConfeccion.Name = "colFechaConfeccion";
        colFechaConfeccion.ReadOnly = true;
        //
        // colCliente
        //
        colCliente.DataPropertyName = "NombreCliente";
        colCliente.FillWeight = 28F;
        colCliente.HeaderText = "Cliente";
        colCliente.Name = "colCliente";
        colCliente.ReadOnly = true;
        //
        // colFechaEvento
        //
        colFechaEvento.DataPropertyName = "FechaEvento";
        estiloFechaEvento.Format = "dd/MM/yyyy";
        colFechaEvento.DefaultCellStyle = estiloFechaEvento;
        colFechaEvento.FillWeight = 15F;
        colFechaEvento.HeaderText = "Evento";
        colFechaEvento.Name = "colFechaEvento";
        colFechaEvento.ReadOnly = true;
        //
        // colHorario
        //
        colHorario.FillWeight = 16F;
        colHorario.HeaderText = "Horario";
        colHorario.Name = "colHorario";
        colHorario.ReadOnly = true;
        //
        // colInvitados
        //
        colInvitados.DataPropertyName = "TotalInvitados";
        estiloInvitados.Alignment = DataGridViewContentAlignment.MiddleRight;
        colInvitados.DefaultCellStyle = estiloInvitados;
        colInvitados.FillWeight = 10F;
        colInvitados.HeaderText = "Invitados";
        colInvitados.Name = "colInvitados";
        colInvitados.ReadOnly = true;
        //
        // colTotal
        //
        colTotal.DataPropertyName = "Total";
        estiloTotal.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTotal.DefaultCellStyle = estiloTotal;
        colTotal.FillWeight = 20F;
        colTotal.HeaderText = "Total";
        colTotal.Name = "colTotal";
        colTotal.ReadOnly = true;
        //
        // colEstado
        //
        colEstado.DataPropertyName = "Estado";
        colEstado.FillWeight = 12F;
        colEstado.HeaderText = "Estado";
        colEstado.Name = "colEstado";
        colEstado.ReadOnly = true;
        //
        // btnAbrirPdf
        //
        btnAbrirPdf.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAbrirPdf.Location = new Point(12, 404);
        btnAbrirPdf.Name = "btnAbrirPdf";
        btnAbrirPdf.Size = new Size(140, 32);
        btnAbrirPdf.TabIndex = 1;
        btnAbrirPdf.Text = "Abrir PDF";
        btnAbrirPdf.UseVisualStyleBackColor = true;
        btnAbrirPdf.Click += btnAbrirPdf_Click;
        //
        // btnAprobar
        //
        btnAprobar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAprobar.Location = new Point(160, 404);
        btnAprobar.Name = "btnAprobar";
        btnAprobar.Size = new Size(140, 32);
        btnAprobar.TabIndex = 3;
        btnAprobar.Text = "Aprobar";
        btnAprobar.UseVisualStyleBackColor = true;
        btnAprobar.Click += btnAprobar_Click;
        //
        // btnRechazar
        //
        btnRechazar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRechazar.Location = new Point(308, 404);
        btnRechazar.Name = "btnRechazar";
        btnRechazar.Size = new Size(140, 32);
        btnRechazar.TabIndex = 4;
        btnRechazar.Text = "Rechazar";
        btnRechazar.UseVisualStyleBackColor = true;
        btnRechazar.Click += btnRechazar_Click;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.Location = new Point(808, 404);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(140, 32);
        btnCerrar.TabIndex = 2;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;
        //
        // FrmHistorial
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 448);
        Controls.Add(dgvHistorial);
        Controls.Add(btnAbrirPdf);
        Controls.Add(btnAprobar);
        Controls.Add(btnRechazar);
        Controls.Add(btnCerrar);
        MinimumSize = new Size(600, 300);
        Name = "FrmHistorial";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Historial de presupuestos";
        ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DataGridView dgvHistorial;
    private DataGridViewTextBoxColumn colNumero;
    private DataGridViewTextBoxColumn colFechaConfeccion;
    private DataGridViewTextBoxColumn colCliente;
    private DataGridViewTextBoxColumn colFechaEvento;
    private DataGridViewTextBoxColumn colHorario;
    private DataGridViewTextBoxColumn colInvitados;
    private DataGridViewTextBoxColumn colTotal;
    private DataGridViewTextBoxColumn colEstado;
    private Button btnAbrirPdf;
    private Button btnAprobar;
    private Button btnRechazar;
    private Button btnCerrar;
}
