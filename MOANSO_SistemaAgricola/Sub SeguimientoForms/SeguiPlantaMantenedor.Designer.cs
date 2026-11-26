namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class SeguiPlantaMantenedor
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
            this.gbDetallesPlanta = new System.Windows.Forms.GroupBox();
            this.btnLimpiarMantPlant = new System.Windows.Forms.Button();
            this.btnInhabilitarMantPlant = new System.Windows.Forms.Button();
            this.btnEditarMantPlant = new System.Windows.Forms.Button();
            this.btnNuevoMantPlant = new System.Windows.Forms.Button();
            this.cbEstadoMant = new System.Windows.Forms.ComboBox();
            this.txVariedadMant = new System.Windows.Forms.TextBox();
            this.txNombreComunMant = new System.Windows.Forms.TextBox();
            this.txCodigoPlantaMant = new System.Windows.Forms.TextBox();
            this.EstadoPlanta = new System.Windows.Forms.Label();
            this.VariedadPlanta = new System.Windows.Forms.Label();
            this.NombreComunPlanta = new System.Windows.Forms.Label();
            this.CodigoPlanta = new System.Windows.Forms.Label();
            this.gbListadoPlanta = new System.Windows.Forms.GroupBox();
            this.dgvMantPlantListado = new System.Windows.Forms.DataGridView();
            this.btnBuscarPlant = new System.Windows.Forms.Button();
            this.txBuscarporCodigoPlant = new System.Windows.Forms.TextBox();
            this.lbBuscarCodigoPlantMant = new System.Windows.Forms.Label();
            this.gbDetallesPlanta.SuspendLayout();
            this.gbListadoPlanta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMantPlantListado)).BeginInit();
            this.SuspendLayout();
            // 
            // gbDetallesPlanta
            // 
            this.gbDetallesPlanta.Controls.Add(this.btnLimpiarMantPlant);
            this.gbDetallesPlanta.Controls.Add(this.btnInhabilitarMantPlant);
            this.gbDetallesPlanta.Controls.Add(this.btnEditarMantPlant);
            this.gbDetallesPlanta.Controls.Add(this.btnNuevoMantPlant);
            this.gbDetallesPlanta.Controls.Add(this.cbEstadoMant);
            this.gbDetallesPlanta.Controls.Add(this.txVariedadMant);
            this.gbDetallesPlanta.Controls.Add(this.txNombreComunMant);
            this.gbDetallesPlanta.Controls.Add(this.txCodigoPlantaMant);
            this.gbDetallesPlanta.Controls.Add(this.EstadoPlanta);
            this.gbDetallesPlanta.Controls.Add(this.VariedadPlanta);
            this.gbDetallesPlanta.Controls.Add(this.NombreComunPlanta);
            this.gbDetallesPlanta.Controls.Add(this.CodigoPlanta);
            this.gbDetallesPlanta.Location = new System.Drawing.Point(6, 7);
            this.gbDetallesPlanta.Name = "gbDetallesPlanta";
            this.gbDetallesPlanta.Size = new System.Drawing.Size(322, 437);
            this.gbDetallesPlanta.TabIndex = 0;
            this.gbDetallesPlanta.TabStop = false;
            this.gbDetallesPlanta.Text = "Detalle de Planta";
            // 
            // btnLimpiarMantPlant
            // 
            this.btnLimpiarMantPlant.Location = new System.Drawing.Point(95, 408);
            this.btnLimpiarMantPlant.Name = "btnLimpiarMantPlant";
            this.btnLimpiarMantPlant.Size = new System.Drawing.Size(112, 23);
            this.btnLimpiarMantPlant.TabIndex = 11;
            this.btnLimpiarMantPlant.Text = "Limpiar";
            this.btnLimpiarMantPlant.UseVisualStyleBackColor = true;
            this.btnLimpiarMantPlant.Click += new System.EventHandler(this.btnLimpiarMantPlant_Click);
            // 
            // btnInhabilitarMantPlant
            // 
            this.btnInhabilitarMantPlant.Location = new System.Drawing.Point(95, 358);
            this.btnInhabilitarMantPlant.Name = "btnInhabilitarMantPlant";
            this.btnInhabilitarMantPlant.Size = new System.Drawing.Size(112, 23);
            this.btnInhabilitarMantPlant.TabIndex = 10;
            this.btnInhabilitarMantPlant.Text = "Inhabilitar";
            this.btnInhabilitarMantPlant.UseVisualStyleBackColor = true;
            this.btnInhabilitarMantPlant.Click += new System.EventHandler(this.btnInhabilitarMantPlant_Click);
            // 
            // btnEditarMantPlant
            // 
            this.btnEditarMantPlant.Location = new System.Drawing.Point(95, 308);
            this.btnEditarMantPlant.Name = "btnEditarMantPlant";
            this.btnEditarMantPlant.Size = new System.Drawing.Size(112, 23);
            this.btnEditarMantPlant.TabIndex = 9;
            this.btnEditarMantPlant.Text = "Editar";
            this.btnEditarMantPlant.UseVisualStyleBackColor = true;
            this.btnEditarMantPlant.Click += new System.EventHandler(this.btnEditarMantPlant_Click);
            // 
            // btnNuevoMantPlant
            // 
            this.btnNuevoMantPlant.Location = new System.Drawing.Point(95, 250);
            this.btnNuevoMantPlant.Name = "btnNuevoMantPlant";
            this.btnNuevoMantPlant.Size = new System.Drawing.Size(117, 23);
            this.btnNuevoMantPlant.TabIndex = 8;
            this.btnNuevoMantPlant.Text = "Nuevo";
            this.btnNuevoMantPlant.UseVisualStyleBackColor = true;
            this.btnNuevoMantPlant.Click += new System.EventHandler(this.btnNuevoMantPlant_Click);
            // 
            // cbEstadoMant
            // 
            this.cbEstadoMant.FormattingEnabled = true;
            this.cbEstadoMant.Items.AddRange(new object[] {
            "Activo",
            "Inactivo"});
            this.cbEstadoMant.Location = new System.Drawing.Point(93, 195);
            this.cbEstadoMant.Name = "cbEstadoMant";
            this.cbEstadoMant.Size = new System.Drawing.Size(207, 24);
            this.cbEstadoMant.TabIndex = 7;
            // 
            // txVariedadMant
            // 
            this.txVariedadMant.Location = new System.Drawing.Point(95, 144);
            this.txVariedadMant.Multiline = true;
            this.txVariedadMant.Name = "txVariedadMant";
            this.txVariedadMant.Size = new System.Drawing.Size(205, 29);
            this.txVariedadMant.TabIndex = 6;
            // 
            // txNombreComunMant
            // 
            this.txNombreComunMant.Location = new System.Drawing.Point(131, 95);
            this.txNombreComunMant.Name = "txNombreComunMant";
            this.txNombreComunMant.Size = new System.Drawing.Size(170, 22);
            this.txNombreComunMant.TabIndex = 5;
            // 
            // txCodigoPlantaMant
            // 
            this.txCodigoPlantaMant.Location = new System.Drawing.Point(131, 49);
            this.txCodigoPlantaMant.Name = "txCodigoPlantaMant";
            this.txCodigoPlantaMant.Size = new System.Drawing.Size(170, 22);
            this.txCodigoPlantaMant.TabIndex = 4;
            // 
            // EstadoPlanta
            // 
            this.EstadoPlanta.AutoSize = true;
            this.EstadoPlanta.Location = new System.Drawing.Point(11, 195);
            this.EstadoPlanta.Name = "EstadoPlanta";
            this.EstadoPlanta.Size = new System.Drawing.Size(53, 16);
            this.EstadoPlanta.TabIndex = 3;
            this.EstadoPlanta.Text = "Estado:";
            // 
            // VariedadPlanta
            // 
            this.VariedadPlanta.AutoSize = true;
            this.VariedadPlanta.Location = new System.Drawing.Point(11, 144);
            this.VariedadPlanta.Name = "VariedadPlanta";
            this.VariedadPlanta.Size = new System.Drawing.Size(66, 16);
            this.VariedadPlanta.TabIndex = 2;
            this.VariedadPlanta.Text = "Variedad:";
            // 
            // NombreComunPlanta
            // 
            this.NombreComunPlanta.AutoSize = true;
            this.NombreComunPlanta.Location = new System.Drawing.Point(11, 95);
            this.NombreComunPlanta.Name = "NombreComunPlanta";
            this.NombreComunPlanta.Size = new System.Drawing.Size(104, 16);
            this.NombreComunPlanta.TabIndex = 1;
            this.NombreComunPlanta.Text = "Nombre Común:";
            // 
            // CodigoPlanta
            // 
            this.CodigoPlanta.AutoSize = true;
            this.CodigoPlanta.Location = new System.Drawing.Point(11, 49);
            this.CodigoPlanta.Name = "CodigoPlanta";
            this.CodigoPlanta.Size = new System.Drawing.Size(114, 16);
            this.CodigoPlanta.TabIndex = 0;
            this.CodigoPlanta.Text = "Codigo de Planta:";
            // 
            // gbListadoPlanta
            // 
            this.gbListadoPlanta.Controls.Add(this.dgvMantPlantListado);
            this.gbListadoPlanta.Controls.Add(this.btnBuscarPlant);
            this.gbListadoPlanta.Controls.Add(this.txBuscarporCodigoPlant);
            this.gbListadoPlanta.Controls.Add(this.lbBuscarCodigoPlantMant);
            this.gbListadoPlanta.Location = new System.Drawing.Point(339, 12);
            this.gbListadoPlanta.Name = "gbListadoPlanta";
            this.gbListadoPlanta.Size = new System.Drawing.Size(452, 431);
            this.gbListadoPlanta.TabIndex = 1;
            this.gbListadoPlanta.TabStop = false;
            this.gbListadoPlanta.Text = "Listado de Planta";
            // 
            // dgvMantPlantListado
            // 
            this.dgvMantPlantListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMantPlantListado.Location = new System.Drawing.Point(10, 59);
            this.dgvMantPlantListado.Name = "dgvMantPlantListado";
            this.dgvMantPlantListado.RowHeadersWidth = 51;
            this.dgvMantPlantListado.RowTemplate.Height = 24;
            this.dgvMantPlantListado.Size = new System.Drawing.Size(441, 366);
            this.dgvMantPlantListado.TabIndex = 3;
            this.dgvMantPlantListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMantPlantListado_CellClick);
            // 
            // btnBuscarPlant
            // 
            this.btnBuscarPlant.Location = new System.Drawing.Point(348, 34);
            this.btnBuscarPlant.Name = "btnBuscarPlant";
            this.btnBuscarPlant.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarPlant.TabIndex = 2;
            this.btnBuscarPlant.Text = "Buscar";
            this.btnBuscarPlant.UseVisualStyleBackColor = true;
            this.btnBuscarPlant.Click += new System.EventHandler(this.btnBuscarPlant_Click);
            // 
            // txBuscarporCodigoPlant
            // 
            this.txBuscarporCodigoPlant.Location = new System.Drawing.Point(151, 33);
            this.txBuscarporCodigoPlant.Name = "txBuscarporCodigoPlant";
            this.txBuscarporCodigoPlant.Size = new System.Drawing.Size(180, 22);
            this.txBuscarporCodigoPlant.TabIndex = 1;
            // 
            // lbBuscarCodigoPlantMant
            // 
            this.lbBuscarCodigoPlantMant.AutoSize = true;
            this.lbBuscarCodigoPlantMant.Location = new System.Drawing.Point(18, 33);
            this.lbBuscarCodigoPlantMant.Name = "lbBuscarCodigoPlantMant";
            this.lbBuscarCodigoPlantMant.Size = new System.Drawing.Size(122, 16);
            this.lbBuscarCodigoPlantMant.TabIndex = 0;
            this.lbBuscarCodigoPlantMant.Text = "Buscar por Codigo:";
            // 
            // SeguiPlantaMantenedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbListadoPlanta);
            this.Controls.Add(this.gbDetallesPlanta);
            this.Name = "SeguiPlantaMantenedor";
            this.Text = "MantPlanta";
            this.gbDetallesPlanta.ResumeLayout(false);
            this.gbDetallesPlanta.PerformLayout();
            this.gbListadoPlanta.ResumeLayout(false);
            this.gbListadoPlanta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMantPlantListado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDetallesPlanta;
        private System.Windows.Forms.GroupBox gbListadoPlanta;
        private System.Windows.Forms.Label EstadoPlanta;
        private System.Windows.Forms.Label VariedadPlanta;
        private System.Windows.Forms.Label NombreComunPlanta;
        private System.Windows.Forms.Label CodigoPlanta;
        private System.Windows.Forms.Button btnNuevoMantPlant;
        private System.Windows.Forms.ComboBox cbEstadoMant;
        private System.Windows.Forms.TextBox txVariedadMant;
        private System.Windows.Forms.TextBox txNombreComunMant;
        private System.Windows.Forms.TextBox txCodigoPlantaMant;
        private System.Windows.Forms.Button btnLimpiarMantPlant;
        private System.Windows.Forms.Button btnInhabilitarMantPlant;
        private System.Windows.Forms.Button btnEditarMantPlant;
        private System.Windows.Forms.Button btnBuscarPlant;
        private System.Windows.Forms.TextBox txBuscarporCodigoPlant;
        private System.Windows.Forms.Label lbBuscarCodigoPlantMant;
        private System.Windows.Forms.DataGridView dgvMantPlantListado;
    }
}