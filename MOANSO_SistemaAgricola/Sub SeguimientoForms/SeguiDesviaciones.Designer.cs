namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class SeguiDesviaciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gpNewDesvia = new System.Windows.Forms.GroupBox();
            this.gbDesviaRegis = new System.Windows.Forms.GroupBox();
            this.lbTipoIncidencia = new System.Windows.Forms.Label();
            this.lbFecha = new System.Windows.Forms.Label();
            this.lbDescripcion = new System.Windows.Forms.Label();
            this.cbtipoInci = new System.Windows.Forms.ComboBox();
            this.dtpFechaDesvi = new System.Windows.Forms.DateTimePicker();
            this.txDescrip = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lbFiltrartipo = new System.Windows.Forms.Label();
            this.btnRefrescarr = new System.Windows.Forms.Button();
            this.cbFiltrarTipo = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gpNewDesvia.SuspendLayout();
            this.gbDesviaRegis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gpNewDesvia
            // 
            this.gpNewDesvia.Controls.Add(this.btnLimpiar);
            this.gpNewDesvia.Controls.Add(this.btnGuardar);
            this.gpNewDesvia.Controls.Add(this.txDescrip);
            this.gpNewDesvia.Controls.Add(this.dtpFechaDesvi);
            this.gpNewDesvia.Controls.Add(this.cbtipoInci);
            this.gpNewDesvia.Controls.Add(this.lbDescripcion);
            this.gpNewDesvia.Controls.Add(this.lbFecha);
            this.gpNewDesvia.Controls.Add(this.lbTipoIncidencia);
            this.gpNewDesvia.Location = new System.Drawing.Point(24, 26);
            this.gpNewDesvia.Name = "gpNewDesvia";
            this.gpNewDesvia.Size = new System.Drawing.Size(340, 412);
            this.gpNewDesvia.TabIndex = 0;
            this.gpNewDesvia.TabStop = false;
            this.gpNewDesvia.Text = "Nueva Desviación";
            // 
            // gbDesviaRegis
            // 
            this.gbDesviaRegis.Controls.Add(this.dataGridView1);
            this.gbDesviaRegis.Controls.Add(this.cbFiltrarTipo);
            this.gbDesviaRegis.Controls.Add(this.btnRefrescarr);
            this.gbDesviaRegis.Controls.Add(this.lbFiltrartipo);
            this.gbDesviaRegis.Location = new System.Drawing.Point(385, 26);
            this.gbDesviaRegis.Name = "gbDesviaRegis";
            this.gbDesviaRegis.Size = new System.Drawing.Size(403, 412);
            this.gbDesviaRegis.TabIndex = 1;
            this.gbDesviaRegis.TabStop = false;
            this.gbDesviaRegis.Text = "Desviaciones Registradas";
            // 
            // lbTipoIncidencia
            // 
            this.lbTipoIncidencia.AutoSize = true;
            this.lbTipoIncidencia.Location = new System.Drawing.Point(21, 62);
            this.lbTipoIncidencia.Name = "lbTipoIncidencia";
            this.lbTipoIncidencia.Size = new System.Drawing.Size(118, 16);
            this.lbTipoIncidencia.TabIndex = 0;
            this.lbTipoIncidencia.Text = "Tipo de Incidencia";
            this.lbTipoIncidencia.Click += new System.EventHandler(this.lbTipoIncidencia_Click);
            // 
            // lbFecha
            // 
            this.lbFecha.AutoSize = true;
            this.lbFecha.Location = new System.Drawing.Point(21, 153);
            this.lbFecha.Name = "lbFecha";
            this.lbFecha.Size = new System.Drawing.Size(45, 16);
            this.lbFecha.TabIndex = 1;
            this.lbFecha.Text = "Fecha";
            // 
            // lbDescripcion
            // 
            this.lbDescripcion.AutoSize = true;
            this.lbDescripcion.Location = new System.Drawing.Point(21, 200);
            this.lbDescripcion.Name = "lbDescripcion";
            this.lbDescripcion.Size = new System.Drawing.Size(79, 16);
            this.lbDescripcion.TabIndex = 2;
            this.lbDescripcion.Text = "Descripción";
            // 
            // cbtipoInci
            // 
            this.cbtipoInci.FormattingEnabled = true;
            this.cbtipoInci.Items.AddRange(new object[] {
            "Plagá ",
            "Enfermedad ",
            "Falta de Nutrientes"});
            this.cbtipoInci.Location = new System.Drawing.Point(150, 59);
            this.cbtipoInci.Name = "cbtipoInci";
            this.cbtipoInci.Size = new System.Drawing.Size(154, 24);
            this.cbtipoInci.TabIndex = 3;
            // 
            // dtpFechaDesvi
            // 
            this.dtpFechaDesvi.Location = new System.Drawing.Point(104, 148);
            this.dtpFechaDesvi.Name = "dtpFechaDesvi";
            this.dtpFechaDesvi.Size = new System.Drawing.Size(200, 22);
            this.dtpFechaDesvi.TabIndex = 4;
            // 
            // txDescrip
            // 
            this.txDescrip.Location = new System.Drawing.Point(16, 230);
            this.txDescrip.Multiline = true;
            this.txDescrip.Name = "txDescrip";
            this.txDescrip.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txDescrip.Size = new System.Drawing.Size(287, 129);
            this.txDescrip.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(37, 374);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(110, 23);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(193, 374);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 23);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // lbFiltrartipo
            // 
            this.lbFiltrartipo.AutoSize = true;
            this.lbFiltrartipo.Location = new System.Drawing.Point(6, 39);
            this.lbFiltrartipo.Name = "lbFiltrartipo";
            this.lbFiltrartipo.Size = new System.Drawing.Size(91, 16);
            this.lbFiltrartipo.TabIndex = 0;
            this.lbFiltrartipo.Text = "Filtrar por tipo:";
            // 
            // btnRefrescarr
            // 
            this.btnRefrescarr.Location = new System.Drawing.Point(275, 40);
            this.btnRefrescarr.Name = "btnRefrescarr";
            this.btnRefrescarr.Size = new System.Drawing.Size(75, 23);
            this.btnRefrescarr.TabIndex = 1;
            this.btnRefrescarr.Text = "Refrescar";
            this.btnRefrescarr.UseVisualStyleBackColor = true;
            // 
            // cbFiltrarTipo
            // 
            this.cbFiltrarTipo.FormattingEnabled = true;
            this.cbFiltrarTipo.Items.AddRange(new object[] {
            "Todos",
            "Plagá ",
            "Enfermedad ",
            "Falta de Nutrientes"});
            this.cbFiltrarTipo.Location = new System.Drawing.Point(103, 39);
            this.cbFiltrarTipo.Name = "cbFiltrarTipo";
            this.cbFiltrarTipo.Size = new System.Drawing.Size(154, 24);
            this.cbFiltrarTipo.TabIndex = 8;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(8, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(389, 322);
            this.dataGridView1.TabIndex = 9;
            // 
            // SeguiDesviaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbDesviaRegis);
            this.Controls.Add(this.gpNewDesvia);
            this.Name = "SeguiDesviaciones";
            this.Text = "Form1";
            this.gpNewDesvia.ResumeLayout(false);
            this.gpNewDesvia.PerformLayout();
            this.gbDesviaRegis.ResumeLayout(false);
            this.gbDesviaRegis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpNewDesvia;
        private System.Windows.Forms.GroupBox gbDesviaRegis;
        private System.Windows.Forms.Label lbTipoIncidencia;
        private System.Windows.Forms.Label lbDescripcion;
        private System.Windows.Forms.Label lbFecha;
        private System.Windows.Forms.ComboBox cbtipoInci;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txDescrip;
        private System.Windows.Forms.DateTimePicker dtpFechaDesvi;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cbFiltrarTipo;
        private System.Windows.Forms.Button btnRefrescarr;
        private System.Windows.Forms.Label lbFiltrartipo;
    }
}