namespace MOANSO_SistemaAgricola
{
    partial class FrmConsultaInformeDesviacion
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
            this.lblSinRegistros = new System.Windows.Forms.Label();
            this.grpDet = new System.Windows.Forms.GroupBox();
            this.lblModulo = new System.Windows.Forms.Label();
            this.cboModulo = new System.Windows.Forms.ComboBox();
            this.lblInforme = new System.Windows.Forms.Label();
            this.txtInforme = new System.Windows.Forms.TextBox();
            this.lblDetalleInforme = new System.Windows.Forms.Label();
            this.txtDetalleInforme = new System.Windows.Forms.TextBox();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.btnConsultarInforme = new System.Windows.Forms.Button();
            this.btnVerInforme = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.toolTipAcciones = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).BeginInit();
            this.dgvMódulo.SuspendLayout();
            this.grpDet.SuspendLayout();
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
            this.columna3});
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
            this.columna2.HeaderText = "Informe de desviación";
            this.columna2.Name = "columna2";
            this.columna2.ReadOnly = true;
            this.columna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // columna3
            // 
            this.columna3.HeaderText = "Consulta";
            this.columna3.Name = "columna3";
            this.columna3.ReadOnly = true;
            this.columna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            // grpDet
            // 
            this.grpDet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDet.Controls.Add(this.lblModulo);
            this.grpDet.Controls.Add(this.cboModulo);
            this.grpDet.Controls.Add(this.lblInforme);
            this.grpDet.Controls.Add(this.txtInforme);
            this.grpDet.Controls.Add(this.lblDetalleInforme);
            this.grpDet.Controls.Add(this.txtDetalleInforme);
            this.grpDet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDet.Location = new System.Drawing.Point(24, 357);
            this.grpDet.Name = "grpDet";
            this.grpDet.Size = new System.Drawing.Size(880, 269);
            this.grpDet.TabIndex = 1;
            this.grpDet.TabStop = false;
            this.grpDet.Text = "Detalle del informe seleccionado";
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
            // cboModulo
            // 
            this.cboModulo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboModulo.Location = new System.Drawing.Point(28, 58);
            this.cboModulo.Name = "cboModulo";
            this.cboModulo.Size = new System.Drawing.Size(375, 23);
            this.cboModulo.TabIndex = 1;
            // 
            // lblInforme
            // 
            this.lblInforme.AutoSize = true;
            this.lblInforme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInforme.Location = new System.Drawing.Point(28, 110);
            this.lblInforme.Name = "lblInforme";
            this.lblInforme.Size = new System.Drawing.Size(124, 15);
            this.lblInforme.TabIndex = 2;
            this.lblInforme.Text = "Informe de desviación";
            // 
            // txtInforme
            // 
            this.txtInforme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtInforme.Location = new System.Drawing.Point(28, 132);
            this.txtInforme.Name = "txtInforme";
            this.txtInforme.ReadOnly = true;
            this.txtInforme.Size = new System.Drawing.Size(375, 23);
            this.txtInforme.TabIndex = 3;
            this.txtInforme.TabStop = false;
            // 
            // lblDetalleInforme
            // 
            this.lblDetalleInforme.AutoSize = true;
            this.lblDetalleInforme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetalleInforme.Location = new System.Drawing.Point(452, 36);
            this.lblDetalleInforme.Name = "lblDetalleInforme";
            this.lblDetalleInforme.Size = new System.Drawing.Size(133, 15);
            this.lblDetalleInforme.TabIndex = 4;
            this.lblDetalleInforme.Text = "Información consultada";
            // 
            // txtDetalleInforme
            // 
            this.txtDetalleInforme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDetalleInforme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetalleInforme.Location = new System.Drawing.Point(452, 58);
            this.txtDetalleInforme.Name = "txtDetalleInforme";
            this.txtDetalleInforme.ReadOnly = true;
            this.txtDetalleInforme.Size = new System.Drawing.Size(375, 23);
            this.txtDetalleInforme.TabIndex = 5;
            this.txtDetalleInforme.TabStop = false;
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
            this.lblTituloListado.Text = "Informes de desviación";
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
            this.lblReferencia.Text = "Especialista Fitosanitario | Fuente: DAS-01 · RFD-20, RFD-21 | Prototipo de prese" +
    "ntación Windows Forms";
            this.lblReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnConsultarInforme
            // 
            this.btnConsultarInforme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConsultarInforme.Enabled = false;
            this.btnConsultarInforme.Location = new System.Drawing.Point(938, 46);
            this.btnConsultarInforme.Name = "btnConsultarInforme";
            this.btnConsultarInforme.Size = new System.Drawing.Size(184, 42);
            this.btnConsultarInforme.TabIndex = 2;
            this.btnConsultarInforme.Text = "Consultar informe";
            this.toolTipAcciones.SetToolTip(this.btnConsultarInforme, "No disponible sin registros y servicios de datos. No se guardan ni envían datos e" +
        "n esta versión.");
            this.btnConsultarInforme.UseVisualStyleBackColor = true;
            this.btnConsultarInforme.Click += new System.EventHandler(this.btnConsultarInforme_Click);
            // 
            // btnVerInforme
            // 
            this.btnVerInforme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerInforme.Enabled = false;
            this.btnVerInforme.Location = new System.Drawing.Point(938, 104);
            this.btnVerInforme.Name = "btnVerInforme";
            this.btnVerInforme.Size = new System.Drawing.Size(184, 42);
            this.btnVerInforme.TabIndex = 3;
            this.btnVerInforme.Text = "Ver informe";
            this.toolTipAcciones.SetToolTip(this.btnVerInforme, "No disponible sin registros y servicios de datos. No se guardan ni envían datos e" +
        "n esta versión.");
            this.btnVerInforme.UseVisualStyleBackColor = true;
            this.btnVerInforme.Click += new System.EventHandler(this.btnVerInforme_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVolver.Location = new System.Drawing.Point(938, 162);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(184, 42);
            this.btnVolver.TabIndex = 4;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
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
            // FrmConsultaInformeDesviacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 684);
            this.Controls.Add(this.lblTituloListado);
            this.Controls.Add(this.dgvMódulo);
            this.Controls.Add(this.grpDet);
            this.Controls.Add(this.lblReferencia);
            this.Controls.Add(this.btnConsultarInforme);
            this.Controls.Add(this.btnVerInforme);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "FrmConsultaInformeDesviacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Consulta del informe de desviación - Sistema Fitosanitario";
            this.Load += new System.EventHandler(this.FrmConsultaInformeDesviacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).EndInit();
            this.dgvMódulo.ResumeLayout(false);
            this.dgvMódulo.PerformLayout();
            this.grpDet.ResumeLayout(false);
            this.grpDet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMódulo;
        private System.Windows.Forms.GroupBox grpDet;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.Label lblSinRegistros;
        private System.Windows.Forms.Label lblModulo;
        private System.Windows.Forms.ComboBox cboModulo;
        private System.Windows.Forms.Label lblInforme;
        private System.Windows.Forms.TextBox txtInforme;
        private System.Windows.Forms.Label lblDetalleInforme;
        private System.Windows.Forms.TextBox txtDetalleInforme;
        private System.Windows.Forms.Button btnConsultarInforme;
        private System.Windows.Forms.Button btnVerInforme;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ToolTip toolTipAcciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna1;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna2;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna3;
    }
}
