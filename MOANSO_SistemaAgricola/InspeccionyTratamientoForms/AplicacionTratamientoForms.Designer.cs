namespace MOANSO_SistemaAgricola.InspeccionyTratamientoForms
{
    partial class AplicacionTratamientoForms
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
            this.grbBuscarTrataInspc = new System.Windows.Forms.GroupBox();
            this.btnBuscarTrataInspc = new System.Windows.Forms.Button();
            this.lbHastaInspc = new System.Windows.Forms.Label();
            this.lbDesdeInspc = new System.Windows.Forms.Label();
            this.grblistostrataInspc = new System.Windows.Forms.GroupBox();
            this.dtgvTratamiListoInspc = new System.Windows.Forms.DataGridView();
            this.grbdetalleapliInspc = new System.Windows.Forms.GroupBox();
            this.dtpFechaAplicacionTrataInspc = new System.Windows.Forms.DateTimePicker();
            this.txDosisaplicadoInspc = new System.Windows.Forms.TextBox();
            this.cbEstadoApliiInspc = new System.Windows.Forms.ComboBox();
            this.cbProductoApliInspc = new System.Windows.Forms.ComboBox();
            this.txDiagnosticoDetaInspc = new System.Windows.Forms.TextBox();
            this.txModuloDetaInspec = new System.Windows.Forms.TextBox();
            this.txTratamiSelecInspc = new System.Windows.Forms.TextBox();
            this.lbEstadoDetaInspc = new System.Windows.Forms.Label();
            this.lbDosisAplicInspc = new System.Windows.Forms.Label();
            this.lbFechaAplicaInspc = new System.Windows.Forms.Label();
            this.lbProducAplicInspc = new System.Windows.Forms.Label();
            this.lbDiagnosDetaInspc = new System.Windows.Forms.Label();
            this.lbModuloDetaInspc = new System.Windows.Forms.Label();
            this.lbTrataSelecInspc = new System.Windows.Forms.Label();
            this.btnRegistrarApliTraInspc = new System.Windows.Forms.Button();
            this.btnLimpiarTrataApliInspc = new System.Windows.Forms.Button();
            this.btnProductosApliTrataInspc = new System.Windows.Forms.Button();
            this.dtpDesdeApliInspec = new System.Windows.Forms.DateTimePicker();
            this.dtpHastaApliInspec = new System.Windows.Forms.DateTimePicker();
            this.grbBuscarTrataInspc.SuspendLayout();
            this.grblistostrataInspc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvTratamiListoInspc)).BeginInit();
            this.grbdetalleapliInspc.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbBuscarTrataInspc
            // 
            this.grbBuscarTrataInspc.Controls.Add(this.dtpHastaApliInspec);
            this.grbBuscarTrataInspc.Controls.Add(this.dtpDesdeApliInspec);
            this.grbBuscarTrataInspc.Controls.Add(this.btnBuscarTrataInspc);
            this.grbBuscarTrataInspc.Controls.Add(this.lbHastaInspc);
            this.grbBuscarTrataInspc.Controls.Add(this.lbDesdeInspc);
            this.grbBuscarTrataInspc.Location = new System.Drawing.Point(14, 7);
            this.grbBuscarTrataInspc.Name = "grbBuscarTrataInspc";
            this.grbBuscarTrataInspc.Size = new System.Drawing.Size(782, 92);
            this.grbBuscarTrataInspc.TabIndex = 0;
            this.grbBuscarTrataInspc.TabStop = false;
            this.grbBuscarTrataInspc.Text = "Buscar tratamientos pendientes";
            // 
            // btnBuscarTrataInspc
            // 
            this.btnBuscarTrataInspc.Location = new System.Drawing.Point(625, 46);
            this.btnBuscarTrataInspc.Name = "btnBuscarTrataInspc";
            this.btnBuscarTrataInspc.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarTrataInspc.TabIndex = 4;
            this.btnBuscarTrataInspc.Text = "Buscar";
            this.btnBuscarTrataInspc.UseVisualStyleBackColor = true;
            this.btnBuscarTrataInspc.Click += new System.EventHandler(this.btnBuscarTrataInspc_Click);
            // 
            // lbHastaInspc
            // 
            this.lbHastaInspc.AutoSize = true;
            this.lbHastaInspc.Location = new System.Drawing.Point(282, 40);
            this.lbHastaInspc.Name = "lbHastaInspc";
            this.lbHastaInspc.Size = new System.Drawing.Size(46, 16);
            this.lbHastaInspc.TabIndex = 1;
            this.lbHastaInspc.Text = "Hasta:";
            // 
            // lbDesdeInspc
            // 
            this.lbDesdeInspc.AutoSize = true;
            this.lbDesdeInspc.Location = new System.Drawing.Point(21, 39);
            this.lbDesdeInspc.Name = "lbDesdeInspc";
            this.lbDesdeInspc.Size = new System.Drawing.Size(51, 16);
            this.lbDesdeInspc.TabIndex = 0;
            this.lbDesdeInspc.Text = "Desde:";
            // 
            // grblistostrataInspc
            // 
            this.grblistostrataInspc.Controls.Add(this.dtgvTratamiListoInspc);
            this.grblistostrataInspc.Location = new System.Drawing.Point(16, 109);
            this.grblistostrataInspc.Name = "grblistostrataInspc";
            this.grblistostrataInspc.Size = new System.Drawing.Size(780, 158);
            this.grblistostrataInspc.TabIndex = 1;
            this.grblistostrataInspc.TabStop = false;
            this.grblistostrataInspc.Text = "Tratamiento listos para aplicar";
            // 
            // dtgvTratamiListoInspc
            // 
            this.dtgvTratamiListoInspc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvTratamiListoInspc.Location = new System.Drawing.Point(7, 27);
            this.dtgvTratamiListoInspc.Name = "dtgvTratamiListoInspc";
            this.dtgvTratamiListoInspc.RowHeadersWidth = 51;
            this.dtgvTratamiListoInspc.RowTemplate.Height = 24;
            this.dtgvTratamiListoInspc.Size = new System.Drawing.Size(772, 130);
            this.dtgvTratamiListoInspc.TabIndex = 0;
            this.dtgvTratamiListoInspc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgvTratamiListoInspc_CellClick);
            // 
            // grbdetalleapliInspc
            // 
            this.grbdetalleapliInspc.Controls.Add(this.dtpFechaAplicacionTrataInspc);
            this.grbdetalleapliInspc.Controls.Add(this.txDosisaplicadoInspc);
            this.grbdetalleapliInspc.Controls.Add(this.cbEstadoApliiInspc);
            this.grbdetalleapliInspc.Controls.Add(this.cbProductoApliInspc);
            this.grbdetalleapliInspc.Controls.Add(this.txDiagnosticoDetaInspc);
            this.grbdetalleapliInspc.Controls.Add(this.txModuloDetaInspec);
            this.grbdetalleapliInspc.Controls.Add(this.txTratamiSelecInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbEstadoDetaInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbDosisAplicInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbFechaAplicaInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbProducAplicInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbDiagnosDetaInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbModuloDetaInspc);
            this.grbdetalleapliInspc.Controls.Add(this.lbTrataSelecInspc);
            this.grbdetalleapliInspc.Location = new System.Drawing.Point(14, 284);
            this.grbdetalleapliInspc.Name = "grbdetalleapliInspc";
            this.grbdetalleapliInspc.Size = new System.Drawing.Size(782, 119);
            this.grbdetalleapliInspc.TabIndex = 2;
            this.grbdetalleapliInspc.TabStop = false;
            this.grbdetalleapliInspc.Text = "Detalles";
            // 
            // dtpFechaAplicacionTrataInspc
            // 
            this.dtpFechaAplicacionTrataInspc.Location = new System.Drawing.Point(682, 58);
            this.dtpFechaAplicacionTrataInspc.Name = "dtpFechaAplicacionTrataInspc";
            this.dtpFechaAplicacionTrataInspc.Size = new System.Drawing.Size(98, 22);
            this.dtpFechaAplicacionTrataInspc.TabIndex = 13;
            // 
            // txDosisaplicadoInspc
            // 
            this.txDosisaplicadoInspc.Location = new System.Drawing.Point(431, 87);
            this.txDosisaplicadoInspc.Name = "txDosisaplicadoInspc";
            this.txDosisaplicadoInspc.Size = new System.Drawing.Size(116, 22);
            this.txDosisaplicadoInspc.TabIndex = 12;
            // 
            // cbEstadoApliiInspc
            // 
            this.cbEstadoApliiInspc.FormattingEnabled = true;
            this.cbEstadoApliiInspc.Location = new System.Drawing.Point(685, 86);
            this.cbEstadoApliiInspc.Name = "cbEstadoApliiInspc";
            this.cbEstadoApliiInspc.Size = new System.Drawing.Size(96, 24);
            this.cbEstadoApliiInspc.TabIndex = 11;
            // 
            // cbProductoApliInspc
            // 
            this.cbProductoApliInspc.FormattingEnabled = true;
            this.cbProductoApliInspc.Location = new System.Drawing.Point(450, 58);
            this.cbProductoApliInspc.Name = "cbProductoApliInspc";
            this.cbProductoApliInspc.Size = new System.Drawing.Size(98, 24);
            this.cbProductoApliInspc.TabIndex = 10;
            // 
            // txDiagnosticoDetaInspc
            // 
            this.txDiagnosticoDetaInspc.Location = new System.Drawing.Point(421, 18);
            this.txDiagnosticoDetaInspc.Name = "txDiagnosticoDetaInspc";
            this.txDiagnosticoDetaInspc.Size = new System.Drawing.Size(344, 22);
            this.txDiagnosticoDetaInspc.TabIndex = 9;
            // 
            // txModuloDetaInspec
            // 
            this.txModuloDetaInspec.Location = new System.Drawing.Point(152, 76);
            this.txModuloDetaInspec.Name = "txModuloDetaInspec";
            this.txModuloDetaInspec.Size = new System.Drawing.Size(166, 22);
            this.txModuloDetaInspec.TabIndex = 8;
            // 
            // txTratamiSelecInspc
            // 
            this.txTratamiSelecInspc.Location = new System.Drawing.Point(183, 30);
            this.txTratamiSelecInspc.Name = "txTratamiSelecInspc";
            this.txTratamiSelecInspc.Size = new System.Drawing.Size(135, 22);
            this.txTratamiSelecInspc.TabIndex = 7;
            // 
            // lbEstadoDetaInspc
            // 
            this.lbEstadoDetaInspc.AutoSize = true;
            this.lbEstadoDetaInspc.Location = new System.Drawing.Point(559, 88);
            this.lbEstadoDetaInspc.Name = "lbEstadoDetaInspc";
            this.lbEstadoDetaInspc.Size = new System.Drawing.Size(118, 16);
            this.lbEstadoDetaInspc.TabIndex = 6;
            this.lbEstadoDetaInspc.Text = "Estado aplicacion:";
            // 
            // lbDosisAplicInspc
            // 
            this.lbDosisAplicInspc.AutoSize = true;
            this.lbDosisAplicInspc.Location = new System.Drawing.Point(328, 88);
            this.lbDosisAplicInspc.Name = "lbDosisAplicInspc";
            this.lbDosisAplicInspc.Size = new System.Drawing.Size(101, 16);
            this.lbDosisAplicInspc.TabIndex = 5;
            this.lbDosisAplicInspc.Text = "Dosis aplicada:";
            // 
            // lbFechaAplicaInspc
            // 
            this.lbFechaAplicaInspc.AutoSize = true;
            this.lbFechaAplicaInspc.Location = new System.Drawing.Point(559, 56);
            this.lbFechaAplicaInspc.Name = "lbFechaAplicaInspc";
            this.lbFechaAplicaInspc.Size = new System.Drawing.Size(113, 16);
            this.lbFechaAplicaInspc.TabIndex = 4;
            this.lbFechaAplicaInspc.Text = "Fecha aplicacion:";
            // 
            // lbProducAplicInspc
            // 
            this.lbProducAplicInspc.AutoSize = true;
            this.lbProducAplicInspc.Location = new System.Drawing.Point(328, 56);
            this.lbProducAplicInspc.Name = "lbProducAplicInspc";
            this.lbProducAplicInspc.Size = new System.Drawing.Size(119, 16);
            this.lbProducAplicInspc.TabIndex = 3;
            this.lbProducAplicInspc.Text = "Producto a aplicar:";
            // 
            // lbDiagnosDetaInspc
            // 
            this.lbDiagnosDetaInspc.AutoSize = true;
            this.lbDiagnosDetaInspc.Location = new System.Drawing.Point(328, 18);
            this.lbDiagnosDetaInspc.Name = "lbDiagnosDetaInspc";
            this.lbDiagnosDetaInspc.Size = new System.Drawing.Size(82, 16);
            this.lbDiagnosDetaInspc.TabIndex = 2;
            this.lbDiagnosDetaInspc.Text = "Diagnostico:";
            // 
            // lbModuloDetaInspc
            // 
            this.lbModuloDetaInspc.AutoSize = true;
            this.lbModuloDetaInspc.Location = new System.Drawing.Point(56, 79);
            this.lbModuloDetaInspc.Name = "lbModuloDetaInspc";
            this.lbModuloDetaInspc.Size = new System.Drawing.Size(55, 16);
            this.lbModuloDetaInspc.TabIndex = 1;
            this.lbModuloDetaInspc.Text = "Modulo:";
            // 
            // lbTrataSelecInspc
            // 
            this.lbTrataSelecInspc.AutoSize = true;
            this.lbTrataSelecInspc.Location = new System.Drawing.Point(6, 27);
            this.lbTrataSelecInspc.Name = "lbTrataSelecInspc";
            this.lbTrataSelecInspc.Size = new System.Drawing.Size(167, 16);
            this.lbTrataSelecInspc.TabIndex = 0;
            this.lbTrataSelecInspc.Text = "Tratamiento seleccionado:";
            // 
            // btnRegistrarApliTraInspc
            // 
            this.btnRegistrarApliTraInspc.Location = new System.Drawing.Point(117, 419);
            this.btnRegistrarApliTraInspc.Name = "btnRegistrarApliTraInspc";
            this.btnRegistrarApliTraInspc.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrarApliTraInspc.TabIndex = 3;
            this.btnRegistrarApliTraInspc.Text = "Registrar";
            this.btnRegistrarApliTraInspc.UseVisualStyleBackColor = true;
            this.btnRegistrarApliTraInspc.Click += new System.EventHandler(this.btnRegistrarApliTraInspc_Click);
            // 
            // btnLimpiarTrataApliInspc
            // 
            this.btnLimpiarTrataApliInspc.Location = new System.Drawing.Point(365, 424);
            this.btnLimpiarTrataApliInspc.Name = "btnLimpiarTrataApliInspc";
            this.btnLimpiarTrataApliInspc.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarTrataApliInspc.TabIndex = 4;
            this.btnLimpiarTrataApliInspc.Text = "Limpiar";
            this.btnLimpiarTrataApliInspc.UseVisualStyleBackColor = true;
            this.btnLimpiarTrataApliInspc.Click += new System.EventHandler(this.btnLimpiarTrataApliInspc_Click);
            // 
            // btnProductosApliTrataInspc
            // 
            this.btnProductosApliTrataInspc.Location = new System.Drawing.Point(637, 423);
            this.btnProductosApliTrataInspc.Name = "btnProductosApliTrataInspc";
            this.btnProductosApliTrataInspc.Size = new System.Drawing.Size(77, 23);
            this.btnProductosApliTrataInspc.TabIndex = 5;
            this.btnProductosApliTrataInspc.Text = "Productos";
            this.btnProductosApliTrataInspc.UseVisualStyleBackColor = true;
            this.btnProductosApliTrataInspc.Click += new System.EventHandler(this.btnProductosApliTrataInspc_Click);
            // 
            // dtpDesdeApliInspec
            // 
            this.dtpDesdeApliInspec.Location = new System.Drawing.Point(79, 41);
            this.dtpDesdeApliInspec.Name = "dtpDesdeApliInspec";
            this.dtpDesdeApliInspec.Size = new System.Drawing.Size(178, 22);
            this.dtpDesdeApliInspec.TabIndex = 5;
            // 
            // dtpHastaApliInspec
            // 
            this.dtpHastaApliInspec.Location = new System.Drawing.Point(334, 41);
            this.dtpHastaApliInspec.Name = "dtpHastaApliInspec";
            this.dtpHastaApliInspec.Size = new System.Drawing.Size(174, 22);
            this.dtpHastaApliInspec.TabIndex = 6;
            // 
            // AplicacionTratamientoForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnProductosApliTrataInspc);
            this.Controls.Add(this.btnLimpiarTrataApliInspc);
            this.Controls.Add(this.btnRegistrarApliTraInspc);
            this.Controls.Add(this.grbdetalleapliInspc);
            this.Controls.Add(this.grblistostrataInspc);
            this.Controls.Add(this.grbBuscarTrataInspc);
            this.Name = "AplicacionTratamientoForms";
            this.Text = "AplicacionTratamiento";
            this.grbBuscarTrataInspc.ResumeLayout(false);
            this.grbBuscarTrataInspc.PerformLayout();
            this.grblistostrataInspc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvTratamiListoInspc)).EndInit();
            this.grbdetalleapliInspc.ResumeLayout(false);
            this.grbdetalleapliInspc.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbBuscarTrataInspc;
        private System.Windows.Forms.Label lbHastaInspc;
        private System.Windows.Forms.Label lbDesdeInspc;
        private System.Windows.Forms.GroupBox grblistostrataInspc;
        private System.Windows.Forms.GroupBox grbdetalleapliInspc;
        private System.Windows.Forms.Label lbEstadoDetaInspc;
        private System.Windows.Forms.Label lbDosisAplicInspc;
        private System.Windows.Forms.Label lbFechaAplicaInspc;
        private System.Windows.Forms.Label lbProducAplicInspc;
        private System.Windows.Forms.Label lbDiagnosDetaInspc;
        private System.Windows.Forms.Label lbModuloDetaInspc;
        private System.Windows.Forms.Label lbTrataSelecInspc;
        private System.Windows.Forms.Button btnBuscarTrataInspc;
        private System.Windows.Forms.DataGridView dtgvTratamiListoInspc;
        private System.Windows.Forms.TextBox txDosisaplicadoInspc;
        private System.Windows.Forms.ComboBox cbEstadoApliiInspc;
        private System.Windows.Forms.ComboBox cbProductoApliInspc;
        private System.Windows.Forms.TextBox txDiagnosticoDetaInspc;
        private System.Windows.Forms.TextBox txModuloDetaInspec;
        private System.Windows.Forms.TextBox txTratamiSelecInspc;
        private System.Windows.Forms.Button btnRegistrarApliTraInspc;
        private System.Windows.Forms.Button btnLimpiarTrataApliInspc;
        private System.Windows.Forms.Button btnProductosApliTrataInspc;
        private System.Windows.Forms.DateTimePicker dtpFechaAplicacionTrataInspc;
        private System.Windows.Forms.DateTimePicker dtpDesdeApliInspec;
        private System.Windows.Forms.DateTimePicker dtpHastaApliInspec;
    }
}