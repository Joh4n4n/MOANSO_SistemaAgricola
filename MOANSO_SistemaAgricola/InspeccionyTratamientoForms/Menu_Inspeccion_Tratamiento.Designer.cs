namespace MOANSO_SistemaAgricola.InspeccionyTratamientoForms
{
    partial class Menu_Inspeccion_Tratamiento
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
            this.AjusteTratamiento = new System.Windows.Forms.Button();
            this.AplicacionTratamiento = new System.Windows.Forms.Button();
            this.AreaConDaño = new System.Windows.Forms.Button();
            this.PlagaEnfermedadDaño = new System.Windows.Forms.Button();
            this.ProductoAplicar = new System.Windows.Forms.Button();
            this.Tratamiento = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // AjusteTratamiento
            // 
            this.AjusteTratamiento.Location = new System.Drawing.Point(40, 49);
            this.AjusteTratamiento.Name = "AjusteTratamiento";
            this.AjusteTratamiento.Size = new System.Drawing.Size(179, 68);
            this.AjusteTratamiento.TabIndex = 0;
            this.AjusteTratamiento.Text = "Ajuste Tratamiento";
            this.AjusteTratamiento.UseVisualStyleBackColor = true;
            this.AjusteTratamiento.Click += new System.EventHandler(this.AjusteTratamiento_Click);
            // 
            // AplicacionTratamiento
            // 
            this.AplicacionTratamiento.Location = new System.Drawing.Point(262, 49);
            this.AplicacionTratamiento.Name = "AplicacionTratamiento";
            this.AplicacionTratamiento.Size = new System.Drawing.Size(179, 68);
            this.AplicacionTratamiento.TabIndex = 1;
            this.AplicacionTratamiento.Text = "Aplicacion Tratamiento";
            this.AplicacionTratamiento.UseVisualStyleBackColor = true;
            this.AplicacionTratamiento.Click += new System.EventHandler(this.AplicacionTratamiento_Click);
            // 
            // AreaConDaño
            // 
            this.AreaConDaño.Location = new System.Drawing.Point(510, 49);
            this.AreaConDaño.Name = "AreaConDaño";
            this.AreaConDaño.Size = new System.Drawing.Size(179, 68);
            this.AreaConDaño.TabIndex = 2;
            this.AreaConDaño.Text = "Muestra de Area Con Daño";
            this.AreaConDaño.UseVisualStyleBackColor = true;
            this.AreaConDaño.Click += new System.EventHandler(this.AreaConDaño_Click);
            // 
            // PlagaEnfermedadDaño
            // 
            this.PlagaEnfermedadDaño.Location = new System.Drawing.Point(40, 159);
            this.PlagaEnfermedadDaño.Name = "PlagaEnfermedadDaño";
            this.PlagaEnfermedadDaño.Size = new System.Drawing.Size(179, 68);
            this.PlagaEnfermedadDaño.TabIndex = 3;
            this.PlagaEnfermedadDaño.Text = "Plaga Enfermedad Daño";
            this.PlagaEnfermedadDaño.UseVisualStyleBackColor = true;
            this.PlagaEnfermedadDaño.Click += new System.EventHandler(this.PlagaEnfermedadDaño_Click);
            // 
            // ProductoAplicar
            // 
            this.ProductoAplicar.Location = new System.Drawing.Point(262, 159);
            this.ProductoAplicar.Name = "ProductoAplicar";
            this.ProductoAplicar.Size = new System.Drawing.Size(179, 68);
            this.ProductoAplicar.TabIndex = 4;
            this.ProductoAplicar.Text = "Producto Aplicar";
            this.ProductoAplicar.UseVisualStyleBackColor = true;
            this.ProductoAplicar.Click += new System.EventHandler(this.ProductoAplicar_Click);
            // 
            // Tratamiento
            // 
            this.Tratamiento.Location = new System.Drawing.Point(510, 159);
            this.Tratamiento.Name = "Tratamiento";
            this.Tratamiento.Size = new System.Drawing.Size(179, 68);
            this.Tratamiento.TabIndex = 5;
            this.Tratamiento.Text = "Tratamiento";
            this.Tratamiento.UseVisualStyleBackColor = true;
            this.Tratamiento.Click += new System.EventHandler(this.Tratamiento_Click);
            // 
            // Menu_Inspeccion_Tratamiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(725, 273);
            this.Controls.Add(this.Tratamiento);
            this.Controls.Add(this.ProductoAplicar);
            this.Controls.Add(this.PlagaEnfermedadDaño);
            this.Controls.Add(this.AreaConDaño);
            this.Controls.Add(this.AplicacionTratamiento);
            this.Controls.Add(this.AjusteTratamiento);
            this.Name = "Menu_Inspeccion_Tratamiento";
            this.Text = "Menu De opciones";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button AjusteTratamiento;
        private System.Windows.Forms.Button AplicacionTratamiento;
        private System.Windows.Forms.Button AreaConDaño;
        private System.Windows.Forms.Button PlagaEnfermedadDaño;
        private System.Windows.Forms.Button ProductoAplicar;
        private System.Windows.Forms.Button Tratamiento;
    }
}