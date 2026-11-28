namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class SeguiProgramacion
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
            this.gbInformacion = new System.Windows.Forms.GroupBox();
            this.btnMantenedorModulo = new System.Windows.Forms.Button();
            this.btnGuardarPro = new System.Windows.Forms.Button();
            this.btnLimpiarPro = new System.Windows.Forms.Button();
            this.cbSupervisorPro = new System.Windows.Forms.ComboBox();
            this.cbModuloPro = new System.Windows.Forms.ComboBox();
            this.dtpFechaEvaluacionPro = new System.Windows.Forms.DateTimePicker();
            this.lbSupervisorPro = new System.Windows.Forms.Label();
            this.lbModuloPro = new System.Windows.Forms.Label();
            this.lbFechaEvaluacion = new System.Windows.Forms.Label();
            this.gbSchedules = new System.Windows.Forms.GroupBox();
            this.dtgvProgramacionRegis = new System.Windows.Forms.DataGridView();
            this.gbInformacion.SuspendLayout();
            this.gbSchedules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvProgramacionRegis)).BeginInit();
            this.SuspendLayout();
            // 
            // gbInformacion
            // 
            this.gbInformacion.Controls.Add(this.btnMantenedorModulo);
            this.gbInformacion.Controls.Add(this.btnGuardarPro);
            this.gbInformacion.Controls.Add(this.btnLimpiarPro);
            this.gbInformacion.Controls.Add(this.cbSupervisorPro);
            this.gbInformacion.Controls.Add(this.cbModuloPro);
            this.gbInformacion.Controls.Add(this.dtpFechaEvaluacionPro);
            this.gbInformacion.Controls.Add(this.lbSupervisorPro);
            this.gbInformacion.Controls.Add(this.lbModuloPro);
            this.gbInformacion.Controls.Add(this.lbFechaEvaluacion);
            this.gbInformacion.Location = new System.Drawing.Point(14, 16);
            this.gbInformacion.Name = "gbInformacion";
            this.gbInformacion.Size = new System.Drawing.Size(304, 426);
            this.gbInformacion.TabIndex = 0;
            this.gbInformacion.TabStop = false;
            this.gbInformacion.Text = "Informacion";
            // 
            // btnMantenedorModulo
            // 
            this.btnMantenedorModulo.Location = new System.Drawing.Point(61, 307);
            this.btnMantenedorModulo.Name = "btnMantenedorModulo";
            this.btnMantenedorModulo.Size = new System.Drawing.Size(150, 48);
            this.btnMantenedorModulo.TabIndex = 8;
            this.btnMantenedorModulo.Text = "Mantenedor Modulo";
            this.btnMantenedorModulo.UseVisualStyleBackColor = true;
            this.btnMantenedorModulo.Click += new System.EventHandler(this.btnMantenedorModulo_Click);
            // 
            // btnGuardarPro
            // 
            this.btnGuardarPro.Location = new System.Drawing.Point(152, 222);
            this.btnGuardarPro.Name = "btnGuardarPro";
            this.btnGuardarPro.Size = new System.Drawing.Size(85, 36);
            this.btnGuardarPro.TabIndex = 7;
            this.btnGuardarPro.Text = "Guardar";
            this.btnGuardarPro.UseVisualStyleBackColor = true;
            this.btnGuardarPro.Click += new System.EventHandler(this.btnGuardarPro_Click);
            // 
            // btnLimpiarPro
            // 
            this.btnLimpiarPro.Location = new System.Drawing.Point(30, 220);
            this.btnLimpiarPro.Name = "btnLimpiarPro";
            this.btnLimpiarPro.Size = new System.Drawing.Size(88, 40);
            this.btnLimpiarPro.TabIndex = 6;
            this.btnLimpiarPro.Text = "Limpiar";
            this.btnLimpiarPro.UseVisualStyleBackColor = true;
            this.btnLimpiarPro.Click += new System.EventHandler(this.btnLimpiarPro_Click);
            // 
            // cbSupervisorPro
            // 
            this.cbSupervisorPro.FormattingEnabled = true;
            this.cbSupervisorPro.Location = new System.Drawing.Point(152, 148);
            this.cbSupervisorPro.Name = "cbSupervisorPro";
            this.cbSupervisorPro.Size = new System.Drawing.Size(121, 24);
            this.cbSupervisorPro.TabIndex = 5;
            // 
            // cbModuloPro
            // 
            this.cbModuloPro.FormattingEnabled = true;
            this.cbModuloPro.Location = new System.Drawing.Point(152, 86);
            this.cbModuloPro.Name = "cbModuloPro";
            this.cbModuloPro.Size = new System.Drawing.Size(121, 24);
            this.cbModuloPro.TabIndex = 4;
            // 
            // dtpFechaEvaluacionPro
            // 
            this.dtpFechaEvaluacionPro.Location = new System.Drawing.Point(152, 43);
            this.dtpFechaEvaluacionPro.Name = "dtpFechaEvaluacionPro";
            this.dtpFechaEvaluacionPro.Size = new System.Drawing.Size(136, 22);
            this.dtpFechaEvaluacionPro.TabIndex = 3;
            // 
            // lbSupervisorPro
            // 
            this.lbSupervisorPro.AutoSize = true;
            this.lbSupervisorPro.Location = new System.Drawing.Point(6, 151);
            this.lbSupervisorPro.Name = "lbSupervisorPro";
            this.lbSupervisorPro.Size = new System.Drawing.Size(78, 16);
            this.lbSupervisorPro.TabIndex = 2;
            this.lbSupervisorPro.Text = "Supervisor: ";
            // 
            // lbModuloPro
            // 
            this.lbModuloPro.AutoSize = true;
            this.lbModuloPro.Location = new System.Drawing.Point(6, 89);
            this.lbModuloPro.Name = "lbModuloPro";
            this.lbModuloPro.Size = new System.Drawing.Size(58, 16);
            this.lbModuloPro.TabIndex = 1;
            this.lbModuloPro.Text = "Modulo: ";
            // 
            // lbFechaEvaluacion
            // 
            this.lbFechaEvaluacion.AutoSize = true;
            this.lbFechaEvaluacion.Location = new System.Drawing.Point(6, 43);
            this.lbFechaEvaluacion.Name = "lbFechaEvaluacion";
            this.lbFechaEvaluacion.Size = new System.Drawing.Size(140, 16);
            this.lbFechaEvaluacion.TabIndex = 0;
            this.lbFechaEvaluacion.Text = "Fecha de Evaluacion: ";
            // 
            // gbSchedules
            // 
            this.gbSchedules.Controls.Add(this.dtgvProgramacionRegis);
            this.gbSchedules.Location = new System.Drawing.Point(335, 16);
            this.gbSchedules.Name = "gbSchedules";
            this.gbSchedules.Size = new System.Drawing.Size(459, 425);
            this.gbSchedules.TabIndex = 1;
            this.gbSchedules.TabStop = false;
            this.gbSchedules.Text = "Programacion registrada";
            // 
            // dtgvProgramacionRegis
            // 
            this.dtgvProgramacionRegis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvProgramacionRegis.Location = new System.Drawing.Point(8, 22);
            this.dtgvProgramacionRegis.Name = "dtgvProgramacionRegis";
            this.dtgvProgramacionRegis.RowHeadersWidth = 51;
            this.dtgvProgramacionRegis.RowTemplate.Height = 24;
            this.dtgvProgramacionRegis.Size = new System.Drawing.Size(450, 402);
            this.dtgvProgramacionRegis.TabIndex = 0;
            // 
            // SeguiProgramacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbSchedules);
            this.Controls.Add(this.gbInformacion);
            this.Name = "SeguiProgramacion";
            this.Text = "Programacion";
            this.gbInformacion.ResumeLayout(false);
            this.gbInformacion.PerformLayout();
            this.gbSchedules.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvProgramacionRegis)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbInformacion;
        private System.Windows.Forms.GroupBox gbSchedules;
        private System.Windows.Forms.ComboBox cbSupervisorPro;
        private System.Windows.Forms.ComboBox cbModuloPro;
        private System.Windows.Forms.DateTimePicker dtpFechaEvaluacionPro;
        private System.Windows.Forms.Label lbSupervisorPro;
        private System.Windows.Forms.Label lbModuloPro;
        private System.Windows.Forms.Label lbFechaEvaluacion;
        private System.Windows.Forms.Button btnGuardarPro;
        private System.Windows.Forms.Button btnLimpiarPro;
        private System.Windows.Forms.Button btnMantenedorModulo;
        private System.Windows.Forms.DataGridView dtgvProgramacionRegis;
    }
}