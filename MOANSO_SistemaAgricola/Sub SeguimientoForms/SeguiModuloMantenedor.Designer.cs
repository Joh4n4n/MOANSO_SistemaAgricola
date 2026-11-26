namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class SeguiModuloMantenedor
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
            this.gbDetalleModulo = new System.Windows.Forms.GroupBox();
            this.btnEditarMo = new System.Windows.Forms.Button();
            this.btnLimpiarModu = new System.Windows.Forms.Button();
            this.btnElimiMo = new System.Windows.Forms.Button();
            this.btnNuevoModu = new System.Windows.Forms.Button();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.cbZonaAgricola = new System.Windows.Forms.ComboBox();
            this.txNombreMo = new System.Windows.Forms.TextBox();
            this.txCodiModulo = new System.Windows.Forms.TextBox();
            this.lbEstadoMant = new System.Windows.Forms.Label();
            this.lbZonaMant = new System.Windows.Forms.Label();
            this.lbNombreModu = new System.Windows.Forms.Label();
            this.lbCodigoMo = new System.Windows.Forms.Label();
            this.dbListadoModulo = new System.Windows.Forms.GroupBox();
            this.dgvMantModulo = new System.Windows.Forms.DataGridView();
            this.btnBuscarModulo = new System.Windows.Forms.Button();
            this.txBuscarporCodigoo = new System.Windows.Forms.TextBox();
            this.lbBuscarporCodigo = new System.Windows.Forms.Label();
            this.gbDetalleModulo.SuspendLayout();
            this.dbListadoModulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMantModulo)).BeginInit();
            this.SuspendLayout();
            // 
            // gbDetalleModulo
            // 
            this.gbDetalleModulo.Controls.Add(this.btnEditarMo);
            this.gbDetalleModulo.Controls.Add(this.btnLimpiarModu);
            this.gbDetalleModulo.Controls.Add(this.btnElimiMo);
            this.gbDetalleModulo.Controls.Add(this.btnNuevoModu);
            this.gbDetalleModulo.Controls.Add(this.cbEstado);
            this.gbDetalleModulo.Controls.Add(this.cbZonaAgricola);
            this.gbDetalleModulo.Controls.Add(this.txNombreMo);
            this.gbDetalleModulo.Controls.Add(this.txCodiModulo);
            this.gbDetalleModulo.Controls.Add(this.lbEstadoMant);
            this.gbDetalleModulo.Controls.Add(this.lbZonaMant);
            this.gbDetalleModulo.Controls.Add(this.lbNombreModu);
            this.gbDetalleModulo.Controls.Add(this.lbCodigoMo);
            this.gbDetalleModulo.Location = new System.Drawing.Point(12, 9);
            this.gbDetalleModulo.Name = "gbDetalleModulo";
            this.gbDetalleModulo.Size = new System.Drawing.Size(318, 431);
            this.gbDetalleModulo.TabIndex = 0;
            this.gbDetalleModulo.TabStop = false;
            this.gbDetalleModulo.Text = "Detalle del Modulo";
            // 
            // btnEditarMo
            // 
            this.btnEditarMo.Location = new System.Drawing.Point(74, 293);
            this.btnEditarMo.Name = "btnEditarMo";
            this.btnEditarMo.Size = new System.Drawing.Size(147, 26);
            this.btnEditarMo.TabIndex = 10;
            this.btnEditarMo.Text = "Editar";
            this.btnEditarMo.UseVisualStyleBackColor = true;
            this.btnEditarMo.Click += new System.EventHandler(this.btnEditarMo_Click);
            // 
            // btnLimpiarModu
            // 
            this.btnLimpiarModu.Location = new System.Drawing.Point(74, 399);
            this.btnLimpiarModu.Name = "btnLimpiarModu";
            this.btnLimpiarModu.Size = new System.Drawing.Size(147, 26);
            this.btnLimpiarModu.TabIndex = 12;
            this.btnLimpiarModu.Text = "Limpiar";
            this.btnLimpiarModu.UseVisualStyleBackColor = true;
            this.btnLimpiarModu.Click += new System.EventHandler(this.btnLimpiarModu_Click);
            // 
            // btnElimiMo
            // 
            this.btnElimiMo.Location = new System.Drawing.Point(74, 350);
            this.btnElimiMo.Name = "btnElimiMo";
            this.btnElimiMo.Size = new System.Drawing.Size(147, 26);
            this.btnElimiMo.TabIndex = 11;
            this.btnElimiMo.Text = "Inhabilitar";
            this.btnElimiMo.UseVisualStyleBackColor = true;
            this.btnElimiMo.Click += new System.EventHandler(this.btnElimiMo_Click);
            // 
            // btnNuevoModu
            // 
            this.btnNuevoModu.Location = new System.Drawing.Point(74, 236);
            this.btnNuevoModu.Name = "btnNuevoModu";
            this.btnNuevoModu.Size = new System.Drawing.Size(147, 26);
            this.btnNuevoModu.TabIndex = 8;
            this.btnNuevoModu.Text = "Nuevo";
            this.btnNuevoModu.UseVisualStyleBackColor = true;
            this.btnNuevoModu.Click += new System.EventHandler(this.btnNuevoModu_Click);
            // 
            // cbEstado
            // 
            this.cbEstado.FormattingEnabled = true;
            this.cbEstado.Location = new System.Drawing.Point(181, 196);
            this.cbEstado.Name = "cbEstado";
            this.cbEstado.Size = new System.Drawing.Size(121, 24);
            this.cbEstado.TabIndex = 7;
            // 
            // cbZonaAgricola
            // 
            this.cbZonaAgricola.FormattingEnabled = true;
            this.cbZonaAgricola.Location = new System.Drawing.Point(181, 142);
            this.cbZonaAgricola.Name = "cbZonaAgricola";
            this.cbZonaAgricola.Size = new System.Drawing.Size(121, 24);
            this.cbZonaAgricola.TabIndex = 6;
            // 
            // txNombreMo
            // 
            this.txNombreMo.Location = new System.Drawing.Point(181, 93);
            this.txNombreMo.Name = "txNombreMo";
            this.txNombreMo.Size = new System.Drawing.Size(121, 22);
            this.txNombreMo.TabIndex = 5;
            // 
            // txCodiModulo
            // 
            this.txCodiModulo.Location = new System.Drawing.Point(181, 53);
            this.txCodiModulo.Name = "txCodiModulo";
            this.txCodiModulo.Size = new System.Drawing.Size(121, 22);
            this.txCodiModulo.TabIndex = 4;
            // 
            // lbEstadoMant
            // 
            this.lbEstadoMant.AutoSize = true;
            this.lbEstadoMant.Location = new System.Drawing.Point(13, 196);
            this.lbEstadoMant.Name = "lbEstadoMant";
            this.lbEstadoMant.Size = new System.Drawing.Size(56, 16);
            this.lbEstadoMant.TabIndex = 3;
            this.lbEstadoMant.Text = "Estado: ";
            // 
            // lbZonaMant
            // 
            this.lbZonaMant.AutoSize = true;
            this.lbZonaMant.Location = new System.Drawing.Point(13, 145);
            this.lbZonaMant.Name = "lbZonaMant";
            this.lbZonaMant.Size = new System.Drawing.Size(94, 16);
            this.lbZonaMant.TabIndex = 2;
            this.lbZonaMant.Text = "Zona Agricola:";
            // 
            // lbNombreModu
            // 
            this.lbNombreModu.AutoSize = true;
            this.lbNombreModu.Location = new System.Drawing.Point(13, 96);
            this.lbNombreModu.Name = "lbNombreModu";
            this.lbNombreModu.Size = new System.Drawing.Size(129, 16);
            this.lbNombreModu.TabIndex = 1;
            this.lbNombreModu.Text = "Nombre del Modulo:";
            // 
            // lbCodigoMo
            // 
            this.lbCodigoMo.AutoSize = true;
            this.lbCodigoMo.Location = new System.Drawing.Point(13, 53);
            this.lbCodigoMo.Name = "lbCodigoMo";
            this.lbCodigoMo.Size = new System.Drawing.Size(127, 16);
            this.lbCodigoMo.TabIndex = 0;
            this.lbCodigoMo.Text = "Codigo del Modulo: ";
            // 
            // dbListadoModulo
            // 
            this.dbListadoModulo.Controls.Add(this.dgvMantModulo);
            this.dbListadoModulo.Controls.Add(this.btnBuscarModulo);
            this.dbListadoModulo.Controls.Add(this.txBuscarporCodigoo);
            this.dbListadoModulo.Controls.Add(this.lbBuscarporCodigo);
            this.dbListadoModulo.Location = new System.Drawing.Point(336, 12);
            this.dbListadoModulo.Name = "dbListadoModulo";
            this.dbListadoModulo.Size = new System.Drawing.Size(462, 437);
            this.dbListadoModulo.TabIndex = 1;
            this.dbListadoModulo.TabStop = false;
            this.dbListadoModulo.Text = "Listado de Modulos";
            // 
            // dgvMantModulo
            // 
            this.dgvMantModulo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMantModulo.Location = new System.Drawing.Point(6, 65);
            this.dgvMantModulo.Name = "dgvMantModulo";
            this.dgvMantModulo.RowHeadersWidth = 51;
            this.dgvMantModulo.RowTemplate.Height = 24;
            this.dgvMantModulo.Size = new System.Drawing.Size(449, 362);
            this.dgvMantModulo.TabIndex = 3;
            this.dgvMantModulo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMantModulo_CellClick);
            // 
            // btnBuscarModulo
            // 
            this.btnBuscarModulo.Location = new System.Drawing.Point(360, 38);
            this.btnBuscarModulo.Name = "btnBuscarModulo";
            this.btnBuscarModulo.Size = new System.Drawing.Size(96, 23);
            this.btnBuscarModulo.TabIndex = 2;
            this.btnBuscarModulo.Text = "Buscar";
            this.btnBuscarModulo.UseVisualStyleBackColor = true;
            this.btnBuscarModulo.Click += new System.EventHandler(this.btnBuscarModulo_Click);
            // 
            // txBuscarporCodigoo
            // 
            this.txBuscarporCodigoo.Location = new System.Drawing.Point(152, 38);
            this.txBuscarporCodigoo.Name = "txBuscarporCodigoo";
            this.txBuscarporCodigoo.Size = new System.Drawing.Size(202, 22);
            this.txBuscarporCodigoo.TabIndex = 1;
            // 
            // lbBuscarporCodigo
            // 
            this.lbBuscarporCodigo.AutoSize = true;
            this.lbBuscarporCodigo.Location = new System.Drawing.Point(24, 41);
            this.lbBuscarporCodigo.Name = "lbBuscarporCodigo";
            this.lbBuscarporCodigo.Size = new System.Drawing.Size(122, 16);
            this.lbBuscarporCodigo.TabIndex = 0;
            this.lbBuscarporCodigo.Text = "Buscar por Codigo:";
            // 
            // SeguiModuloMantenedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dbListadoModulo);
            this.Controls.Add(this.gbDetalleModulo);
            this.Name = "SeguiModuloMantenedor";
            this.Text = "MantModulo";
            this.gbDetalleModulo.ResumeLayout(false);
            this.gbDetalleModulo.PerformLayout();
            this.dbListadoModulo.ResumeLayout(false);
            this.dbListadoModulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMantModulo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDetalleModulo;
        private System.Windows.Forms.GroupBox dbListadoModulo;
        private System.Windows.Forms.Label lbEstadoMant;
        private System.Windows.Forms.Label lbZonaMant;
        private System.Windows.Forms.Label lbNombreModu;
        private System.Windows.Forms.Label lbCodigoMo;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.ComboBox cbZonaAgricola;
        private System.Windows.Forms.TextBox txNombreMo;
        private System.Windows.Forms.TextBox txCodiModulo;
        private System.Windows.Forms.Button btnEditarMo;
        private System.Windows.Forms.Button btnLimpiarModu;
        private System.Windows.Forms.Button btnElimiMo;
        private System.Windows.Forms.Button btnNuevoModu;
        private System.Windows.Forms.Button btnBuscarModulo;
        private System.Windows.Forms.TextBox txBuscarporCodigoo;
        private System.Windows.Forms.Label lbBuscarporCodigo;
        private System.Windows.Forms.DataGridView dgvMantModulo;
    }
}