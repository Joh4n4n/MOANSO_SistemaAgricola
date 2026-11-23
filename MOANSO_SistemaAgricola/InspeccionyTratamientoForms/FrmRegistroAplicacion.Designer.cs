namespace MOANSO_SistemaAgricola
{
    partial class FrmRegistroAplicacion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvTratamiento = new System.Windows.Forms.DataGridView();
            this.columna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSinRegistros = new System.Windows.Forms.Label();
            this.grpDat = new System.Windows.Forms.GroupBox();
            this.lblTratamiento = new System.Windows.Forms.Label();
            this.cboTratamiento = new System.Windows.Forms.ComboBox();
            this.lblFechaAplicacion = new System.Windows.Forms.Label();
            this.dtpFechaAplicacion = new System.Windows.Forms.DateTimePicker();
            this.lblProducto = new System.Windows.Forms.Label();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.lblDosis = new System.Windows.Forms.Label();
            this.txtDosis = new System.Windows.Forms.TextBox();
            this.lblAreaAplicada = new System.Windows.Forms.Label();
            this.txtAreaAplicada = new System.Windows.Forms.TextBox();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.btnNuevoRegistro = new System.Windows.Forms.Button();
            this.btnRegistrarAplicacion = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.toolTipAcciones = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTratamiento)).BeginInit();
            this.dgvTratamiento.SuspendLayout();
            this.grpDat.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTratamiento
            // 
            this.dgvTratamiento.AllowUserToAddRows = false;
            this.dgvTratamiento.AllowUserToDeleteRows = false;
            this.dgvTratamiento.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTratamiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTratamiento.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvTratamiento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTratamiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTratamiento.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columna1,
            this.columna2,
            this.columna3,
            this.columna4});
            this.dgvTratamiento.Controls.Add(this.lblSinRegistros);
            this.dgvTratamiento.EnableHeadersVisualStyles = false;
            this.dgvTratamiento.Location = new System.Drawing.Point(24, 42);
            this.dgvTratamiento.MultiSelect = false;
            this.dgvTratamiento.Name = "dgvTratamiento";
            this.dgvTratamiento.ReadOnly = true;
            this.dgvTratamiento.RowHeadersVisible = false;
            this.dgvTratamiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTratamiento.Size = new System.Drawing.Size(880, 282);
            this.dgvTratamiento.TabIndex = 0;
            // 
            // columna1
            // 
            this.columna1.HeaderText = "Tratamiento";
            this.columna1.Name = "columna1";
            this.columna1.ReadOnly = true;
            this.columna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna2
            // 
            this.columna2.HeaderText = "Fecha";
            this.columna2.Name = "columna2";
            this.columna2.ReadOnly = true;
            this.columna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna3
            // 
            this.columna3.HeaderText = "Producto";
            this.columna3.Name = "columna3";
            this.columna3.ReadOnly = true;
            this.columna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna4
            // 
            this.columna4.HeaderText = "Área aplicada";
            this.columna4.Name = "columna4";
            this.columna4.ReadOnly = true;
            this.columna4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblSinRegistros
            // 
            this.lblSinRegistros.AutoSize = true;
            this.lblSinRegistros.BackColor = System.Drawing.SystemColors.Window;
            this.lblSinRegistros.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSinRegistros.Location = new System.Drawing.Point(12, 90);
            this.lblSinRegistros.Name = "lblSinRegistros";
            this.lblSinRegistros.Size = new System.Drawing.Size(241, 15);
            this.lblSinRegistros.TabIndex = 2;
            this.lblSinRegistros.Text = "Sin registros cargados (prototipo de interfaz)";
            // 
            // grpDat
            // 
            this.grpDat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDat.Controls.Add(this.lblTratamiento);
            this.grpDat.Controls.Add(this.cboTratamiento);
            this.grpDat.Controls.Add(this.lblFechaAplicacion);
            this.grpDat.Controls.Add(this.dtpFechaAplicacion);
            this.grpDat.Controls.Add(this.lblProducto);
            this.grpDat.Controls.Add(this.txtProducto);
            this.grpDat.Controls.Add(this.lblDosis);
            this.grpDat.Controls.Add(this.txtDosis);
            this.grpDat.Controls.Add(this.lblAreaAplicada);
            this.grpDat.Controls.Add(this.txtAreaAplicada);
            this.grpDat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDat.Location = new System.Drawing.Point(24, 357);
            this.grpDat.Name = "grpDat";
            this.grpDat.Size = new System.Drawing.Size(880, 269);
            this.grpDat.TabIndex = 1;
            this.grpDat.TabStop = false;
            this.grpDat.Text = "Datos de aplicación en campo";
            // 
            // lblTratamiento
            // 
            this.lblTratamiento.AutoSize = true;
            this.lblTratamiento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTratamiento.Location = new System.Drawing.Point(28, 36);
            this.lblTratamiento.Name = "lblTratamiento";
            this.lblTratamiento.Size = new System.Drawing.Size(125, 15);
            this.lblTratamiento.TabIndex = 0;
            this.lblTratamiento.Text = "Tratamiento aprobado";
            // 
            // cboTratamiento
            // 
            this.cboTratamiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTratamiento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTratamiento.Location = new System.Drawing.Point(28, 58);
            this.cboTratamiento.Name = "cboTratamiento";
            this.cboTratamiento.Size = new System.Drawing.Size(375, 23);
            this.cboTratamiento.TabIndex = 1;
            // 
            // lblFechaAplicacion
            // 
            this.lblFechaAplicacion.AutoSize = true;
            this.lblFechaAplicacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaAplicacion.Location = new System.Drawing.Point(28, 102);
            this.lblFechaAplicacion.Name = "lblFechaAplicacion";
            this.lblFechaAplicacion.Size = new System.Drawing.Size(111, 15);
            this.lblFechaAplicacion.TabIndex = 2;
            this.lblFechaAplicacion.Text = "Fecha de aplicación";
            // 
            // dtpFechaAplicacion
            // 
            this.dtpFechaAplicacion.Checked = false;
            this.dtpFechaAplicacion.CustomFormat = "dd/MM/yyyy";
            this.dtpFechaAplicacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaAplicacion.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaAplicacion.Location = new System.Drawing.Point(28, 124);
            this.dtpFechaAplicacion.Name = "dtpFechaAplicacion";
            this.dtpFechaAplicacion.ShowCheckBox = true;
            this.dtpFechaAplicacion.Size = new System.Drawing.Size(375, 23);
            this.dtpFechaAplicacion.TabIndex = 3;
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProducto.Location = new System.Drawing.Point(28, 168);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(104, 15);
            this.lblProducto.TabIndex = 4;
            this.lblProducto.Text = "Producto aplicado";
            // 
            // txtProducto
            // 
            this.txtProducto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProducto.Location = new System.Drawing.Point(28, 190);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.Size = new System.Drawing.Size(375, 23);
            this.txtProducto.TabIndex = 5;
            // 
            // lblDosis
            // 
            this.lblDosis.AutoSize = true;
            this.lblDosis.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDosis.Location = new System.Drawing.Point(452, 36);
            this.lblDosis.Name = "lblDosis";
            this.lblDosis.Size = new System.Drawing.Size(82, 15);
            this.lblDosis.TabIndex = 6;
            this.lblDosis.Text = "Dosis aplicada";
            // 
            // txtDosis
            // 
            this.txtDosis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDosis.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDosis.Location = new System.Drawing.Point(452, 58);
            this.txtDosis.Name = "txtDosis";
            this.txtDosis.Size = new System.Drawing.Size(375, 23);
            this.txtDosis.TabIndex = 7;
            // 
            // lblAreaAplicada
            // 
            this.lblAreaAplicada.AutoSize = true;
            this.lblAreaAplicada.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAreaAplicada.Location = new System.Drawing.Point(452, 102);
            this.lblAreaAplicada.Name = "lblAreaAplicada";
            this.lblAreaAplicada.Size = new System.Drawing.Size(78, 15);
            this.lblAreaAplicada.TabIndex = 8;
            this.lblAreaAplicada.Text = "Área aplicada";
            // 
            // txtAreaAplicada
            // 
            this.txtAreaAplicada.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaAplicada.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAreaAplicada.Location = new System.Drawing.Point(452, 124);
            this.txtAreaAplicada.Name = "txtAreaAplicada";
            this.txtAreaAplicada.Size = new System.Drawing.Size(375, 23);
            this.txtAreaAplicada.TabIndex = 9;
            // 
            // lblTituloListado
            // 
            this.lblTituloListado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTituloListado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloListado.Location = new System.Drawing.Point(24, 14);
            this.lblTituloListado.Name = "lblTituloListado";
            this.lblTituloListado.Size = new System.Drawing.Size(880, 24);
            this.lblTituloListado.TabIndex = 0;
            this.lblTituloListado.Text = "Aplicaciones registradas";
            // 
            // lblReferencia
            // 
            this.lblReferencia.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReferencia.AutoEllipsis = true;
            this.lblReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReferencia.Location = new System.Drawing.Point(0, 648);
            this.lblReferencia.Name = "lblReferencia";
            this.lblReferencia.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblReferencia.Size = new System.Drawing.Size(1164, 36);
            this.lblReferencia.TabIndex = 2;
            this.lblReferencia.Text = "Supervisor de Aplicación | Fuente: DAS-04 · RFD-16 | Prototipo de presentación Wi" +
    "ndows Forms";
            this.lblReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNuevoRegistro
            // 
            this.btnNuevoRegistro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevoRegistro.Location = new System.Drawing.Point(938, 46);
            this.btnNuevoRegistro.Name = "btnNuevoRegistro";
            this.btnNuevoRegistro.Size = new System.Drawing.Size(184, 42);
            this.btnNuevoRegistro.TabIndex = 2;
            this.btnNuevoRegistro.Text = "Nuevo registro";
            this.btnNuevoRegistro.UseVisualStyleBackColor = true;
            this.btnNuevoRegistro.Click += new System.EventHandler(this.btnNuevoRegistro_Click);
            // 
            // btnRegistrarAplicacion
            // 
            this.btnRegistrarAplicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarAplicacion.Enabled = false;
            this.btnRegistrarAplicacion.Location = new System.Drawing.Point(938, 104);
            this.btnRegistrarAplicacion.Name = "btnRegistrarAplicacion";
            this.btnRegistrarAplicacion.Size = new System.Drawing.Size(184, 42);
            this.btnRegistrarAplicacion.TabIndex = 3;
            this.btnRegistrarAplicacion.Text = "Registrar aplicación";
            this.toolTipAcciones.SetToolTip(this.btnRegistrarAplicacion, "No disponible sin registros y servicios de datos. No se guardan ni envían datos e" +
        "n esta versión.");
            this.btnRegistrarAplicacion.UseVisualStyleBackColor = true;
            this.btnRegistrarAplicacion.Click += new System.EventHandler(this.btnRegistrarAplicacion_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Location = new System.Drawing.Point(938, 162);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(184, 42);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.Location = new System.Drawing.Point(938, 220);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(184, 42);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // toolTipAcciones
            // 
            this.toolTipAcciones.ShowAlways = true;
            // 
            // FrmRegistroAplicacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 684);
            this.Controls.Add(this.lblTituloListado);
            this.Controls.Add(this.dgvTratamiento);
            this.Controls.Add(this.grpDat);
            this.Controls.Add(this.lblReferencia);
            this.Controls.Add(this.btnNuevoRegistro);
            this.Controls.Add(this.btnRegistrarAplicacion);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "FrmRegistroAplicacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registro de la aplicación realizada - Sistema Fitosanitario";
            this.Load += new System.EventHandler(this.FrmRegistroAplicacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTratamiento)).EndInit();
            this.dgvTratamiento.ResumeLayout(false);
            this.dgvTratamiento.PerformLayout();
            this.grpDat.ResumeLayout(false);
            this.grpDat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTratamiento;
        private System.Windows.Forms.GroupBox grpDat;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.Label lblSinRegistros;
        private System.Windows.Forms.Label lblTratamiento;
        private System.Windows.Forms.ComboBox cboTratamiento;
        private System.Windows.Forms.Label lblFechaAplicacion;
        private System.Windows.Forms.DateTimePicker dtpFechaAplicacion;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label lblDosis;
        private System.Windows.Forms.TextBox txtDosis;
        private System.Windows.Forms.Label lblAreaAplicada;
        private System.Windows.Forms.TextBox txtAreaAplicada;
        private System.Windows.Forms.Button btnNuevoRegistro;
        private System.Windows.Forms.Button btnRegistrarAplicacion;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ToolTip toolTipAcciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna1;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna2;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna3;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna4;
    }
}
