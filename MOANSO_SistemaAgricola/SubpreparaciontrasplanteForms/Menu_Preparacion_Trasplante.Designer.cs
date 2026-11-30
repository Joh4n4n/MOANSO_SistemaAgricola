namespace MOANSO_SistemaAgricola.SubpreparaciontrasplanteForms
{
    partial class Menu_Preparacion_Trasplante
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
            this.InformeDeEstado = new System.Windows.Forms.Button();
            this.MantenedorHerramienta = new System.Windows.Forms.Button();
            this.MantenedorMaquinaria = new System.Windows.Forms.Button();
            this.SolicitudDeRecursos = new System.Windows.Forms.Button();
            this.OredenDeTrasplante = new System.Windows.Forms.Button();
            this.MantenedorModulo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // InformeDeEstado
            // 
            this.InformeDeEstado.Location = new System.Drawing.Point(37, 50);
            this.InformeDeEstado.Name = "InformeDeEstado";
            this.InformeDeEstado.Size = new System.Drawing.Size(186, 95);
            this.InformeDeEstado.TabIndex = 0;
            this.InformeDeEstado.Text = "Informe de Estado";
            this.InformeDeEstado.UseVisualStyleBackColor = true;
            this.InformeDeEstado.Click += new System.EventHandler(this.InformeDeEstado_Click);
            // 
            // MantenedorHerramienta
            // 
            this.MantenedorHerramienta.Location = new System.Drawing.Point(249, 50);
            this.MantenedorHerramienta.Name = "MantenedorHerramienta";
            this.MantenedorHerramienta.Size = new System.Drawing.Size(186, 95);
            this.MantenedorHerramienta.TabIndex = 1;
            this.MantenedorHerramienta.Text = "Mantenedor Herramienta";
            this.MantenedorHerramienta.UseVisualStyleBackColor = true;
            this.MantenedorHerramienta.Click += new System.EventHandler(this.MantenedorHerramienta_Click);
            // 
            // MantenedorMaquinaria
            // 
            this.MantenedorMaquinaria.Location = new System.Drawing.Point(480, 50);
            this.MantenedorMaquinaria.Name = "MantenedorMaquinaria";
            this.MantenedorMaquinaria.Size = new System.Drawing.Size(186, 95);
            this.MantenedorMaquinaria.TabIndex = 2;
            this.MantenedorMaquinaria.Text = "Mantenedor Maquinaria";
            this.MantenedorMaquinaria.UseVisualStyleBackColor = true;
            this.MantenedorMaquinaria.Click += new System.EventHandler(this.MantenedorMaquinaria_Click);
            // 
            // SolicitudDeRecursos
            // 
            this.SolicitudDeRecursos.Location = new System.Drawing.Point(480, 188);
            this.SolicitudDeRecursos.Name = "SolicitudDeRecursos";
            this.SolicitudDeRecursos.Size = new System.Drawing.Size(186, 95);
            this.SolicitudDeRecursos.TabIndex = 3;
            this.SolicitudDeRecursos.Text = "Solicitud de Recursos";
            this.SolicitudDeRecursos.UseVisualStyleBackColor = true;
            this.SolicitudDeRecursos.Click += new System.EventHandler(this.SolicitudDeRecursos_Click);
            // 
            // OredenDeTrasplante
            // 
            this.OredenDeTrasplante.Location = new System.Drawing.Point(249, 188);
            this.OredenDeTrasplante.Name = "OredenDeTrasplante";
            this.OredenDeTrasplante.Size = new System.Drawing.Size(186, 95);
            this.OredenDeTrasplante.TabIndex = 4;
            this.OredenDeTrasplante.Text = "Orden De trasplante";
            this.OredenDeTrasplante.UseVisualStyleBackColor = true;
            this.OredenDeTrasplante.Click += new System.EventHandler(this.OredenDeTrasplante_Click);
            // 
            // MantenedorModulo
            // 
            this.MantenedorModulo.Location = new System.Drawing.Point(37, 188);
            this.MantenedorModulo.Name = "MantenedorModulo";
            this.MantenedorModulo.Size = new System.Drawing.Size(186, 95);
            this.MantenedorModulo.TabIndex = 5;
            this.MantenedorModulo.Text = "Mantenedor Modulo";
            this.MantenedorModulo.UseVisualStyleBackColor = true;
            this.MantenedorModulo.Click += new System.EventHandler(this.MantenedorModulo_Click);
            // 
            // Menu_Preparacion_Trasplante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 347);
            this.Controls.Add(this.MantenedorModulo);
            this.Controls.Add(this.OredenDeTrasplante);
            this.Controls.Add(this.SolicitudDeRecursos);
            this.Controls.Add(this.MantenedorMaquinaria);
            this.Controls.Add(this.MantenedorHerramienta);
            this.Controls.Add(this.InformeDeEstado);
            this.Name = "Menu_Preparacion_Trasplante";
            this.Text = "Menu_Preparacion_Trasplante";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button InformeDeEstado;
        private System.Windows.Forms.Button MantenedorHerramienta;
        private System.Windows.Forms.Button MantenedorMaquinaria;
        private System.Windows.Forms.Button SolicitudDeRecursos;
        private System.Windows.Forms.Button OredenDeTrasplante;
        private System.Windows.Forms.Button MantenedorModulo;
    }
}