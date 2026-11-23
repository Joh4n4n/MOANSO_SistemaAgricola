namespace MOANSO_SistemaAgricola
{
    partial class FrmConsultaModulos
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
            System.Windows.Forms.DataGridViewCellStyle encabezado = new System.Windows.Forms.DataGridViewCellStyle();
            this.components = new System.ComponentModel.Container();
            this.dgvMódulo = new System.Windows.Forms.DataGridView();
            this.grpCon = new System.Windows.Forms.GroupBox();
            this.lblTituloListado = new System.Windows.Forms.Label();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.lblSinRegistros = new System.Windows.Forms.Label();
            this.lblModulo = new System.Windows.Forms.Label();
            this.cboModulo = new System.Windows.Forms.ComboBox();
            this.lblListadoModulos = new System.Windows.Forms.Label();
            this.txtListadoModulos = new System.Windows.Forms.TextBox();
            this.btnConsultarModulos = new System.Windows.Forms.Button();
            this.btnVerFicha = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.toolTipAcciones = new System.Windows.Forms.ToolTip(this.components);
            this.columna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).BeginInit();
            this.dgvMódulo.SuspendLayout();
            this.grpCon.SuspendLayout();
            this.SuspendLayout();
            this.dgvMódulo.Name = "dgvMódulo";
            this.grpCon.Name = "grpCon";
            this.lblTituloListado.Name = "lblTituloListado";
            this.lblReferencia.Name = "lblReferencia";
            this.lblSinRegistros.Name = "lblSinRegistros";
            this.lblModulo.Name = "lblModulo";
            this.lblModulo.Font = System.Drawing.SystemFonts.MessageBoxFont;
            this.cboModulo.Name = "cboModulo";
            this.cboModulo.Font = System.Drawing.SystemFonts.MessageBoxFont;
            this.lblListadoModulos.Name = "lblListadoModulos";
            this.lblListadoModulos.Font = System.Drawing.SystemFonts.MessageBoxFont;
            this.txtListadoModulos.Name = "txtListadoModulos";
            this.txtListadoModulos.Font = System.Drawing.SystemFonts.MessageBoxFont;
            this.btnConsultarModulos.Name = "btnConsultarModulos";
            this.btnVerFicha.Name = "btnVerFicha";
            this.btnSalir.Name = "btnSalir";
            this.lblTituloListado.Location = new System.Drawing.Point(24, 14);
            this.lblTituloListado.Size = new System.Drawing.Size(880, 24);
            this.lblTituloListado.Font = new System.Drawing.Font(System.Drawing.SystemFonts.MessageBoxFont, System.Drawing.FontStyle.Bold);
            this.lblTituloListado.Text = "Módulos para recorrer";
            this.lblTituloListado.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvMódulo.Location = new System.Drawing.Point(24, 42);
            this.dgvMódulo.Size = new System.Drawing.Size(880, 282);
            this.dgvMódulo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvMódulo.ReadOnly = true;
            this.dgvMódulo.AllowUserToAddRows = false;
            this.dgvMódulo.AllowUserToDeleteRows = false;
            this.dgvMódulo.AllowUserToOrderColumns = false;
            this.dgvMódulo.MultiSelect = false;
            this.dgvMódulo.RowHeadersVisible = false;
            this.dgvMódulo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMódulo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMódulo.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvMódulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvMódulo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMódulo.TabIndex = 0;
            encabezado.BackColor = System.Drawing.SystemColors.ControlLight;
            encabezado.ForeColor = System.Drawing.SystemColors.ControlText;
            encabezado.Font = new System.Drawing.Font(System.Drawing.SystemFonts.MessageBoxFont, System.Drawing.FontStyle.Bold);
            this.dgvMódulo.ColumnHeadersDefaultCellStyle = encabezado;
            this.dgvMódulo.EnableHeadersVisualStyles = false;
            this.dgvMódulo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.columna1, this.columna2, this.columna3 });
            this.columna1.Name = "columna1";
            this.columna1.HeaderText = "Módulo";
            this.columna1.ReadOnly = true;
            this.columna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.columna2.Name = "columna2";
            this.columna2.HeaderText = "Estado actual";
            this.columna2.ReadOnly = true;
            this.columna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.columna3.Name = "columna3";
            this.columna3.HeaderText = "Acción";
            this.columna3.ReadOnly = true;
            this.columna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.lblSinRegistros.Location = new System.Drawing.Point(12, 90);
            this.lblSinRegistros.Size = new System.Drawing.Size(520, 22);
            this.lblSinRegistros.Text = "Sin registros cargados (prototipo de interfaz)";
            this.lblSinRegistros.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSinRegistros.BackColor = System.Drawing.SystemColors.Window;
            this.lblSinRegistros.AutoSize = true;
            this.dgvMódulo.Controls.Add(this.lblSinRegistros);
            this.grpCon.Location = new System.Drawing.Point(24, 357);
            this.grpCon.Size = new System.Drawing.Size(880, 269);
            this.grpCon.Text = "Consulta del módulo";
            this.grpCon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpCon.TabIndex = 1;
            this.grpCon.TabStop = false;
            this.grpCon.Font = new System.Drawing.Font(System.Drawing.SystemFonts.MessageBoxFont, System.Drawing.FontStyle.Bold);
            this.lblModulo.Location = new System.Drawing.Point(28, 36);
            this.lblModulo.Size = new System.Drawing.Size(375, 20);
            this.lblModulo.Text = "Módulo";
            this.lblModulo.AutoSize = true;
            this.lblModulo.TabIndex = 0;
            this.cboModulo.Location = new System.Drawing.Point(28, 58);
            this.cboModulo.Size = new System.Drawing.Size(375, 28);
            this.cboModulo.TabIndex = 1;
            this.cboModulo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.grpCon.Controls.Add(this.lblModulo);
            this.grpCon.Controls.Add(this.cboModulo);
            this.lblListadoModulos.Location = new System.Drawing.Point(452, 36);
            this.lblListadoModulos.Size = new System.Drawing.Size(375, 20);
            this.lblListadoModulos.Text = "Listado de módulos por recorrer";
            this.lblListadoModulos.AutoSize = true;
            this.lblListadoModulos.TabIndex = 2;
            this.txtListadoModulos.Location = new System.Drawing.Point(452, 58);
            this.txtListadoModulos.Size = new System.Drawing.Size(375, 28);
            this.txtListadoModulos.TabIndex = 3;
            this.txtListadoModulos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtListadoModulos.ReadOnly = true;
            this.txtListadoModulos.TabStop = false;
            this.grpCon.Controls.Add(this.lblListadoModulos);
            this.grpCon.Controls.Add(this.txtListadoModulos);
            this.btnConsultarModulos.Location = new System.Drawing.Point(938, 46);
            this.btnConsultarModulos.Size = new System.Drawing.Size(184, 42);
            this.btnConsultarModulos.Text = "Consultar módulos";
            this.btnConsultarModulos.UseVisualStyleBackColor = true;
            this.btnConsultarModulos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnConsultarModulos.TabIndex = 2;
            this.btnConsultarModulos.Click += new System.EventHandler(this.btnConsultarModulos_Click);
            this.btnConsultarModulos.Enabled = false;
            this.toolTipAcciones.SetToolTip(this.btnConsultarModulos, "No disponible sin registros y servicios de datos. No se guardan ni envían datos en esta versión.");
            this.btnVerFicha.Location = new System.Drawing.Point(938, 104);
            this.btnVerFicha.Size = new System.Drawing.Size(184, 42);
            this.btnVerFicha.Text = "Ver ficha";
            this.btnVerFicha.UseVisualStyleBackColor = true;
            this.btnVerFicha.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnVerFicha.TabIndex = 3;
            this.btnVerFicha.Click += new System.EventHandler(this.btnVerFicha_Click);
            this.toolTipAcciones.SetToolTip(this.btnVerFicha, "Abrir la pantalla de detalle. Sin datos cargados, se muestra vacía.");
            this.btnSalir.Location = new System.Drawing.Point(938, 162);
            this.btnSalir.Size = new System.Drawing.Size(184, 42);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.lblReferencia.Location = new System.Drawing.Point(0, 648);
            this.lblReferencia.Size = new System.Drawing.Size(1164, 36);
            this.lblReferencia.Text = "Trabajador de campo | Fuente: DAS-02 · RFD-22 | Prototipo de presentación Windows Forms";
            this.lblReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReferencia.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReferencia.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblReferencia.AutoEllipsis = true;
            this.toolTipAcciones.ShowAlways = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 684);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Font = System.Drawing.SystemFonts.MessageBoxFont;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmConsultaModulos";
            this.Text = "Consulta de módulos - Sistema Fitosanitario";
            this.Controls.Add(this.lblTituloListado);
            this.Controls.Add(this.dgvMódulo);
            this.Controls.Add(this.grpCon);
            this.Controls.Add(this.lblReferencia);
            this.Controls.Add(this.btnConsultarModulos);
            this.Controls.Add(this.btnVerFicha);
            this.Controls.Add(this.btnSalir);
            this.dgvMódulo.ResumeLayout(false);
            this.dgvMódulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMódulo)).EndInit();
            this.grpCon.ResumeLayout(false);
            this.grpCon.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMódulo;
        private System.Windows.Forms.GroupBox grpCon;
        private System.Windows.Forms.Label lblTituloListado;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.Label lblSinRegistros;
        private System.Windows.Forms.Label lblModulo;
        private System.Windows.Forms.ComboBox cboModulo;
        private System.Windows.Forms.Label lblListadoModulos;
        private System.Windows.Forms.TextBox txtListadoModulos;
        private System.Windows.Forms.Button btnConsultarModulos;
        private System.Windows.Forms.Button btnVerFicha;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ToolTip toolTipAcciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna1;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna2;
        private System.Windows.Forms.DataGridViewTextBoxColumn columna3;
    }
}
