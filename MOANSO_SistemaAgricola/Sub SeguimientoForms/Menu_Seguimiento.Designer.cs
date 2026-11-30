namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    partial class Menu_Seguimiento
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
            this.Desviaciones = new System.Windows.Forms.Button();
            this.Evaluacion = new System.Windows.Forms.Button();
            this.MantenedorModulo = new System.Windows.Forms.Button();
            this.MantenedorPlanta = new System.Windows.Forms.Button();
            this.Programacion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Desviaciones
            // 
            this.Desviaciones.Location = new System.Drawing.Point(37, 27);
            this.Desviaciones.Name = "Desviaciones";
            this.Desviaciones.Size = new System.Drawing.Size(174, 70);
            this.Desviaciones.TabIndex = 0;
            this.Desviaciones.Text = "Desviaciones";
            this.Desviaciones.UseVisualStyleBackColor = true;
            this.Desviaciones.Click += new System.EventHandler(this.Desviaciones_Click);
            // 
            // Evaluacion
            // 
            this.Evaluacion.Location = new System.Drawing.Point(250, 27);
            this.Evaluacion.Name = "Evaluacion";
            this.Evaluacion.Size = new System.Drawing.Size(174, 70);
            this.Evaluacion.TabIndex = 1;
            this.Evaluacion.Text = "Evaluacion";
            this.Evaluacion.UseVisualStyleBackColor = true;
            this.Evaluacion.Click += new System.EventHandler(this.Evaluacion_Click);
            // 
            // MantenedorModulo
            // 
            this.MantenedorModulo.Location = new System.Drawing.Point(37, 146);
            this.MantenedorModulo.Name = "MantenedorModulo";
            this.MantenedorModulo.Size = new System.Drawing.Size(174, 70);
            this.MantenedorModulo.TabIndex = 2;
            this.MantenedorModulo.Text = "Mantenedor Modulo";
            this.MantenedorModulo.UseVisualStyleBackColor = true;
            this.MantenedorModulo.Click += new System.EventHandler(this.MantenedorModulo_Click);
            // 
            // MantenedorPlanta
            // 
            this.MantenedorPlanta.Location = new System.Drawing.Point(250, 146);
            this.MantenedorPlanta.Name = "MantenedorPlanta";
            this.MantenedorPlanta.Size = new System.Drawing.Size(174, 70);
            this.MantenedorPlanta.TabIndex = 3;
            this.MantenedorPlanta.Text = "Mantenedor Planta";
            this.MantenedorPlanta.UseVisualStyleBackColor = true;
            this.MantenedorPlanta.Click += new System.EventHandler(this.MantenedorPlanta_Click);
            // 
            // Programacion
            // 
            this.Programacion.Location = new System.Drawing.Point(469, 79);
            this.Programacion.Name = "Programacion";
            this.Programacion.Size = new System.Drawing.Size(174, 70);
            this.Programacion.TabIndex = 4;
            this.Programacion.Text = "Programacion";
            this.Programacion.UseVisualStyleBackColor = true;
            this.Programacion.Click += new System.EventHandler(this.Programacion_Click);
            // 
            // Menu_Seguimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(679, 248);
            this.Controls.Add(this.Programacion);
            this.Controls.Add(this.MantenedorPlanta);
            this.Controls.Add(this.MantenedorModulo);
            this.Controls.Add(this.Evaluacion);
            this.Controls.Add(this.Desviaciones);
            this.Name = "Menu_Seguimiento";
            this.Text = "Menu_Seguimiento";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Desviaciones;
        private System.Windows.Forms.Button Evaluacion;
        private System.Windows.Forms.Button MantenedorModulo;
        private System.Windows.Forms.Button MantenedorPlanta;
        private System.Windows.Forms.Button Programacion;
    }
}