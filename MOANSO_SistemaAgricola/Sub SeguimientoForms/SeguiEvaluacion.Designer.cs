namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class SeguiEvaluacion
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
            this.gbEvaluacionFito = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgvEvaluacionModelo = new System.Windows.Forms.DataGridView();
            this.btnMantenedorPlanta = new System.Windows.Forms.Button();
            this.btnLimpiarModelo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.gbPlantas = new System.Windows.Forms.GroupBox();
            this.txCarac = new System.Windows.Forms.TextBox();
            this.txPerdidas = new System.Windows.Forms.TextBox();
            this.txPlantasAfec = new System.Windows.Forms.TextBox();
            this.txPlantasEva = new System.Windows.Forms.TextBox();
            this.lbCarac = new System.Windows.Forms.Label();
            this.lbPerdi = new System.Windows.Forms.Label();
            this.lbPlantasafec = new System.Windows.Forms.Label();
            this.lbPlantasAfect = new System.Windows.Forms.Label();
            this.cbSeleccionarPro = new System.Windows.Forms.ComboBox();
            this.lbSeleccionarPro = new System.Windows.Forms.Label();
            this.gbEvaluacionFito.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvEvaluacionModelo)).BeginInit();
            this.gbPlantas.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbEvaluacionFito
            // 
            this.gbEvaluacionFito.Controls.Add(this.groupBox1);
            this.gbEvaluacionFito.Controls.Add(this.btnMantenedorPlanta);
            this.gbEvaluacionFito.Controls.Add(this.btnLimpiarModelo);
            this.gbEvaluacionFito.Controls.Add(this.btnGuardar);
            this.gbEvaluacionFito.Controls.Add(this.gbPlantas);
            this.gbEvaluacionFito.Controls.Add(this.cbSeleccionarPro);
            this.gbEvaluacionFito.Controls.Add(this.lbSeleccionarPro);
            this.gbEvaluacionFito.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbEvaluacionFito.Location = new System.Drawing.Point(14, 20);
            this.gbEvaluacionFito.Name = "gbEvaluacionFito";
            this.gbEvaluacionFito.Size = new System.Drawing.Size(768, 475);
            this.gbEvaluacionFito.TabIndex = 0;
            this.gbEvaluacionFito.TabStop = false;
            this.gbEvaluacionFito.Text = "Evaluacion de Modelo Fitosanitario";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgvEvaluacionModelo);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(16, 291);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(740, 174);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Evaluaciones recientes";
            // 
            // dtgvEvaluacionModelo
            // 
            this.dtgvEvaluacionModelo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvEvaluacionModelo.Location = new System.Drawing.Point(6, 19);
            this.dtgvEvaluacionModelo.Name = "dtgvEvaluacionModelo";
            this.dtgvEvaluacionModelo.RowHeadersWidth = 51;
            this.dtgvEvaluacionModelo.RowTemplate.Height = 24;
            this.dtgvEvaluacionModelo.Size = new System.Drawing.Size(733, 154);
            this.dtgvEvaluacionModelo.TabIndex = 0;
            // 
            // btnMantenedorPlanta
            // 
            this.btnMantenedorPlanta.Location = new System.Drawing.Point(536, 189);
            this.btnMantenedorPlanta.Name = "btnMantenedorPlanta";
            this.btnMantenedorPlanta.Size = new System.Drawing.Size(194, 46);
            this.btnMantenedorPlanta.TabIndex = 5;
            this.btnMantenedorPlanta.Text = "Mantenedor Planta";
            this.btnMantenedorPlanta.UseVisualStyleBackColor = true;
            this.btnMantenedorPlanta.Click += new System.EventHandler(this.btnMantenedorPlanta_Click);
            // 
            // btnLimpiarModelo
            // 
            this.btnLimpiarModelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiarModelo.Location = new System.Drawing.Point(645, 113);
            this.btnLimpiarModelo.Name = "btnLimpiarModelo";
            this.btnLimpiarModelo.Size = new System.Drawing.Size(95, 38);
            this.btnLimpiarModelo.TabIndex = 4;
            this.btnLimpiarModelo.Text = "Limpiar";
            this.btnLimpiarModelo.UseVisualStyleBackColor = true;
            this.btnLimpiarModelo.Click += new System.EventHandler(this.btnLimpiarModelo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(536, 113);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(103, 38);
            this.btnGuardar.TabIndex = 3;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // gbPlantas
            // 
            this.gbPlantas.Controls.Add(this.txCarac);
            this.gbPlantas.Controls.Add(this.txPerdidas);
            this.gbPlantas.Controls.Add(this.txPlantasAfec);
            this.gbPlantas.Controls.Add(this.txPlantasEva);
            this.gbPlantas.Controls.Add(this.lbCarac);
            this.gbPlantas.Controls.Add(this.lbPerdi);
            this.gbPlantas.Controls.Add(this.lbPlantasafec);
            this.gbPlantas.Controls.Add(this.lbPlantasAfect);
            this.gbPlantas.Location = new System.Drawing.Point(13, 89);
            this.gbPlantas.Name = "gbPlantas";
            this.gbPlantas.Size = new System.Drawing.Size(499, 192);
            this.gbPlantas.TabIndex = 2;
            this.gbPlantas.TabStop = false;
            // 
            // txCarac
            // 
            this.txCarac.Location = new System.Drawing.Point(172, 139);
            this.txCarac.Multiline = true;
            this.txCarac.Name = "txCarac";
            this.txCarac.Size = new System.Drawing.Size(310, 47);
            this.txCarac.TabIndex = 7;
            // 
            // txPerdidas
            // 
            this.txPerdidas.Location = new System.Drawing.Point(172, 93);
            this.txPerdidas.Name = "txPerdidas";
            this.txPerdidas.Size = new System.Drawing.Size(100, 28);
            this.txPerdidas.TabIndex = 6;
            // 
            // txPlantasAfec
            // 
            this.txPlantasAfec.Location = new System.Drawing.Point(172, 51);
            this.txPlantasAfec.Name = "txPlantasAfec";
            this.txPlantasAfec.Size = new System.Drawing.Size(100, 28);
            this.txPlantasAfec.TabIndex = 5;
            // 
            // txPlantasEva
            // 
            this.txPlantasEva.Location = new System.Drawing.Point(172, 16);
            this.txPlantasEva.Name = "txPlantasEva";
            this.txPlantasEva.Size = new System.Drawing.Size(100, 28);
            this.txPlantasEva.TabIndex = 4;
            // 
            // lbCarac
            // 
            this.lbCarac.AutoSize = true;
            this.lbCarac.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCarac.Location = new System.Drawing.Point(17, 141);
            this.lbCarac.Name = "lbCarac";
            this.lbCarac.Size = new System.Drawing.Size(102, 16);
            this.lbCarac.TabIndex = 3;
            this.lbCarac.Text = "Caracteristicas: ";
            // 
            // lbPerdi
            // 
            this.lbPerdi.AutoSize = true;
            this.lbPerdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPerdi.Location = new System.Drawing.Point(17, 100);
            this.lbPerdi.Name = "lbPerdi";
            this.lbPerdi.Size = new System.Drawing.Size(65, 16);
            this.lbPerdi.TabIndex = 2;
            this.lbPerdi.Text = "Perdidas:";
            // 
            // lbPlantasafec
            // 
            this.lbPlantasafec.AutoSize = true;
            this.lbPlantasafec.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlantasafec.Location = new System.Drawing.Point(17, 59);
            this.lbPlantasafec.Name = "lbPlantasafec";
            this.lbPlantasafec.Size = new System.Drawing.Size(122, 16);
            this.lbPlantasafec.TabIndex = 1;
            this.lbPlantasafec.Text = "Plantas Afectadas: ";
            // 
            // lbPlantasAfect
            // 
            this.lbPlantasAfect.AutoSize = true;
            this.lbPlantasAfect.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlantasAfect.Location = new System.Drawing.Point(17, 24);
            this.lbPlantasAfect.Name = "lbPlantasAfect";
            this.lbPlantasAfect.Size = new System.Drawing.Size(123, 16);
            this.lbPlantasAfect.TabIndex = 0;
            this.lbPlantasAfect.Text = "Plantas Evaluadas:";
            // 
            // cbSeleccionarPro
            // 
            this.cbSeleccionarPro.FormattingEnabled = true;
            this.cbSeleccionarPro.Location = new System.Drawing.Point(185, 45);
            this.cbSeleccionarPro.Name = "cbSeleccionarPro";
            this.cbSeleccionarPro.Size = new System.Drawing.Size(328, 30);
            this.cbSeleccionarPro.TabIndex = 1;
            // 
            // lbSeleccionarPro
            // 
            this.lbSeleccionarPro.AutoSize = true;
            this.lbSeleccionarPro.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSeleccionarPro.Location = new System.Drawing.Point(6, 53);
            this.lbSeleccionarPro.Name = "lbSeleccionarPro";
            this.lbSeleccionarPro.Size = new System.Drawing.Size(173, 16);
            this.lbSeleccionarPro.TabIndex = 0;
            this.lbSeleccionarPro.Text = "Seleccionar Programación: ";
            // 
            // SeguiEvaluacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.gbEvaluacionFito);
            this.Name = "SeguiEvaluacion";
            this.Text = "Evaluacion";
            this.gbEvaluacionFito.ResumeLayout(false);
            this.gbEvaluacionFito.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvEvaluacionModelo)).EndInit();
            this.gbPlantas.ResumeLayout(false);
            this.gbPlantas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbEvaluacionFito;
        private System.Windows.Forms.Label lbSeleccionarPro;
        private System.Windows.Forms.GroupBox gbPlantas;
        private System.Windows.Forms.ComboBox cbSeleccionarPro;
        private System.Windows.Forms.Label lbCarac;
        private System.Windows.Forms.Label lbPerdi;
        private System.Windows.Forms.Label lbPlantasafec;
        private System.Windows.Forms.Label lbPlantasAfect;
        private System.Windows.Forms.TextBox txPerdidas;
        private System.Windows.Forms.TextBox txPlantasAfec;
        private System.Windows.Forms.TextBox txPlantasEva;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgvEvaluacionModelo;
        private System.Windows.Forms.Button btnMantenedorPlanta;
        private System.Windows.Forms.Button btnLimpiarModelo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txCarac;
    }
}