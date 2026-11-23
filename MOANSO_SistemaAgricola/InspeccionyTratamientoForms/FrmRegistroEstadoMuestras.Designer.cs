namespace MOANSO_SistemaAgricola
{
    partial class FrmRegistroEstadoMuestras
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
            this.dgvMódulo = new System.Windows.Forms.DataGridView();
            this.columna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSinRegistros = new System.Windows.Forms.Label();
            this.grpDat = new System.Windows.Forms.GroupBox();
            this.lblModulo = new System.Windows.Forms.Label();
            this.txtModulo = new System.Windows.Forms.TextBox();
            this.lblEstadoObservado = new System.Windows.Forms.Label();
            this.txtEstadoObservado = new System.Windows.Forms.TextBox();
            this.lblAreaDano = new System.Windows.Forms.Label();
            this.txtAreaDano = new System.Windows.Forms.TextBox();
            this.lblMuestras = new System.Windows.Forms.Label();
            this.txtMuestras = new System.Windows.Forms.TextBox();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.btnRegistrarEstado = new System.Windows.Forms.Button();
            this.btnRegistrarMuestras = new System.Windows.Forms.Button();
            this.btnCorregirDatos = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.toolTipAcciones = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).BeginInit();
            this.dgvMódulo.SuspendLayout();
            this.grpDat.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMódulo
            // 
            this.dgvMódulo.AllowUserToAddRows = false;
            this.dgvMódulo.AllowUserToDeleteRows = false;
            this.dgvMódulo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMódulo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMódulo.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvMódulo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMódulo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMódulo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columna1,
            this.columna2,
            this.columna3,
            this.columna4});
            this.dgvMódulo.Controls.Add(this.lblSinRegistros);
            this.dgvMódulo.EnableHeadersVisualStyles = false;
            this.dgvMódulo.Location = new System.Drawing.Point(24, 42);
            this.dgvMódulo.MultiSelect = false;
            this.dgvMódulo.Name = "dgvMódulo";
            this.dgvMódulo.ReadOnly = true;
            this.dgvMódulo.RowHeadersVisible = false;
            this.dgvMódulo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMódulo.Size = new System.Drawing.Size(880, 282);
            this.dgvMódulo.TabIndex = 0;
            // 
            // columna1
            // 
            this.columna1.HeaderText = "Módulo";
            this.columna1.Name = "columna1";
            this.columna1.ReadOnly = true;
            this.columna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna2
            // 
            this.columna2.HeaderText = "Área con daño";
            this.columna2.Name = "columna2";
            this.columna2.ReadOnly = true;
            this.columna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna3
            // 
            this.columna3.HeaderText = "Muestra";
            this.columna3.Name = "columna3";
            this.columna3.ReadOnly = true;
            this.columna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna4
            // 
            this.columna4.HeaderText = "Registro";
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
            this.grpDat.Controls.Add(this.lblModulo);
            this.grpDat.Controls.Add(this.txtModulo);
            this.grpDat.Controls.Add(this.lblEstadoObservado);
            this.grpDat.Controls.Add(this.txtEstadoObservado);
            this.grpDat.Controls.Add(this.lblAreaDano);
            this.grpDat.Controls.Add(this.txtAreaDano);
            this.grpDat.Controls.Add(this.lblMuestras);
            this.grpDat.Controls.Add(this.txtMuestras);
            this.grpDat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDat.Location = new System.Drawing.Point(24, 357);
            this.grpDat.Name = "grpDat";
            this.grpDat.Size = new System.Drawing.Size(880, 269);
            this.grpDat.TabIndex = 1;
            this.grpDat.TabStop = false;
            this.grpDat.Text = "Datos observados en campo";
            // 
            // lblModulo
            // 
            this.lblModulo.AutoSize = true;
            this.lblModulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModulo.Location = new System.Drawing.Point(28, 36);
            this.lblModulo.Name = "lblModulo";
            this.lblModulo.Size = new System.Drawing.Size(49, 15);
            this.lblModulo.TabIndex = 0;
            this.lblModulo.Text = "Módulo";
            // 
            // txtModulo
            // 
            this.txtModulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtModulo.Location = new System.Drawing.Point(28, 58);
            this.txtModulo.Name = "txtModulo";
            this.txtModulo.ReadOnly = true;
            this.txtModulo.Size = new System.Drawing.Size(375, 23);
            this.txtModulo.TabIndex = 1;
            this.txtModulo.TabStop = false;
            // 
            // lblEstadoObservado
            // 
            this.lblEstadoObservado.AutoSize = true;
            this.lblEstadoObservado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstadoObservado.Location = new System.Drawing.Point(28, 110);
            this.lblEstadoObservado.Name = "lblEstadoObservado";
            this.lblEstadoObservado.Size = new System.Drawing.Size(142, 15);
            this.lblEstadoObservado.TabIndex = 2;
            this.lblEstadoObservado.Text = "Estado general observado";
            // 
            // txtEstadoObservado
            // 
            this.txtEstadoObservado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEstadoObservado.Location = new System.Drawing.Point(28, 132);
            this.txtEstadoObservado.Name = "txtEstadoObservado";
            this.txtEstadoObservado.Size = new System.Drawing.Size(375, 23);
            this.txtEstadoObservado.TabIndex = 3;
            // 
            // lblAreaDano
            // 
            this.lblAreaDano.AutoSize = true;
            this.lblAreaDano.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAreaDano.Location = new System.Drawing.Point(452, 36);
            this.lblAreaDano.Name = "lblAreaDano";
            this.lblAreaDano.Size = new System.Drawing.Size(84, 15);
            this.lblAreaDano.TabIndex = 4;
            this.lblAreaDano.Text = "Área con daño";
            // 
            // txtAreaDano
            // 
            this.txtAreaDano.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaDano.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAreaDano.Location = new System.Drawing.Point(452, 58);
            this.txtAreaDano.Name = "txtAreaDano";
            this.txtAreaDano.Size = new System.Drawing.Size(375, 23);
            this.txtAreaDano.TabIndex = 5;
            // 
            // lblMuestras
            // 
            this.lblMuestras.AutoSize = true;
            this.lblMuestras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMuestras.Location = new System.Drawing.Point(452, 110);
            this.lblMuestras.Name = "lblMuestras";
            this.lblMuestras.Size = new System.Drawing.Size(104, 15);
            this.lblMuestras.TabIndex = 6;
            this.lblMuestras.Text = "Muestras tomadas";
            // 
            // txtMuestras
            // 
            this.txtMuestras.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMuestras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMuestras.Location = new System.Drawing.Point(452, 132);
            this.txtMuestras.Name = "txtMuestras";
            this.txtMuestras.Size = new System.Drawing.Size(375, 23);
            this.txtMuestras.TabIndex = 7;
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
            this.lblTituloListado.Text = "Muestras y observaciones registradas";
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
            this.lblReferencia.Text = "Trabajador de campo | Fuente: DAS-02 · RFD-07, RFD-08, RFD-09 | Prototipo de pres" +
    "entación Windows Forms";
            this.lblReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRegistrarEstado
            // 
            this.btnRegistrarEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarEstado.Enabled = false;
            this.btnRegistrarEstado.Location = new System.Drawing.Point(938, 46);
            this.btnRegistrarEstado.Name = "btnRegistrarEstado";
            this.btnRegistrarEstado.Size = new System.Drawing.Size(184, 42);
            this.btnRegistrarEstado.TabIndex = 2;
            this.btnRegistrarEstado.Text = "Registrar estado";
            this.toolTipAcciones.SetToolTip(this.btnRegistrarEstado, "No disponible sin registros y servicios de datos. No se guardan ni envían datos e" +
        "n esta versión.");
            this.btnRegistrarEstado.UseVisualStyleBackColor = true;
            this.btnRegistrarEstado.Click += new System.EventHandler(this.btnRegistrarEstado_Click);
            // 
            // btnRegistrarMuestras
            // 
            this.btnRegistrarMuestras.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarMuestras.Enabled = false;
            this.btnRegistrarMuestras.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarMuestras.Location = new System.Drawing.Point(938, 104);
            this.btnRegistrarMuestras.Name = "btnRegistrarMuestras";
            this.btnRegistrarMuestras.Size = new System.Drawing.Size(184, 42);
            this.btnRegistrarMuestras.TabIndex = 3;
            this.btnRegistrarMuestras.Text = "Registrar muestras";
            this.toolTipAcciones.SetToolTip(this.btnRegistrarMuestras, "No disponible sin registros y servicios de datos. No se guardan ni envían datos e" +
        "n esta versión.");
            this.btnRegistrarMuestras.UseVisualStyleBackColor = true;
            this.btnRegistrarMuestras.Click += new System.EventHandler(this.btnRegistrarMuestras_Click);
            // 
            // btnCorregirDatos
            // 
            this.btnCorregirDatos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCorregirDatos.Location = new System.Drawing.Point(938, 162);
            this.btnCorregirDatos.Name = "btnCorregirDatos";
            this.btnCorregirDatos.Size = new System.Drawing.Size(184, 42);
            this.btnCorregirDatos.TabIndex = 4;
            this.btnCorregirDatos.Text = "Corregir datos";
            this.btnCorregirDatos.UseVisualStyleBackColor = true;
            this.btnCorregirDatos.Click += new System.EventHandler(this.btnCorregirDatos_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Location = new System.Drawing.Point(938, 220);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(184, 42);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.Location = new System.Drawing.Point(938, 278);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(184, 42);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // toolTipAcciones
            // 
            this.toolTipAcciones.ShowAlways = true;
            // 
            // FrmRegistroEstadoMuestras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 684);
            this.Controls.Add(this.lblTituloListado);
            this.Controls.Add(this.dgvMódulo);
            this.Controls.Add(this.grpDat);
            this.Controls.Add(this.lblReferencia);
            this.Controls.Add(this.btnRegistrarEstado);
            this.Controls.Add(this.btnRegistrarMuestras);
            this.Controls.Add(this.btnCorregirDatos);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "FrmRegistroEstadoMuestras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registro de estado y muestras - Sistema Fitosanitario";
            this.Load += new System.EventHandler(this.FrmRegistroEstadoMuestras_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).EndInit();
            this.dgvMódulo.ResumeLayout(false);
            this.dgvMódulo.PerformLayout();
            this.grpDat.ResumeLayout(false);
            this.grpDat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMódulo;
        private System.Windows.Forms.GroupBox grpDat;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.Label lblSinRegistros;
        private System.Windows.Forms.Label lblModulo;
        private System.Windows.Forms.TextBox txtModulo;
        private System.Windows.Forms.Label lblEstadoObservado;
        private System.Windows.Forms.TextBox txtEstadoObservado;
        private System.Windows.Forms.Label lblAreaDano;
        private System.Windows.Forms.TextBox txtAreaDano;
        private System.Windows.Forms.Label lblMuestras;
        private System.Windows.Forms.TextBox txtMuestras;
        private System.Windows.Forms.Button btnRegistrarEstado;
        private System.Windows.Forms.Button btnRegistrarMuestras;
        private System.Windows.Forms.Button btnCorregirDatos;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ToolTip toolTipAcciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna1;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna2;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna3;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna4;
    }
}
