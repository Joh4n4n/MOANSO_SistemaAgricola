namespace MOANSO_SistemaAgricola.Sub_Trasplante_Froms
{
    partial class Menu_Trasplante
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
            this.Pantalla1 = new System.Windows.Forms.Button();
            this.Pantalla2 = new System.Windows.Forms.Button();
            this.Pantalla4 = new System.Windows.Forms.Button();
            this.Pantalla3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Pantalla1
            // 
            this.Pantalla1.Location = new System.Drawing.Point(57, 33);
            this.Pantalla1.Name = "Pantalla1";
            this.Pantalla1.Size = new System.Drawing.Size(161, 83);
            this.Pantalla1.TabIndex = 0;
            this.Pantalla1.Text = "Pantalla 1";
            this.Pantalla1.UseVisualStyleBackColor = true;
            this.Pantalla1.Click += new System.EventHandler(this.Pantalla1_Click);
            // 
            // Pantalla2
            // 
            this.Pantalla2.Location = new System.Drawing.Point(309, 33);
            this.Pantalla2.Name = "Pantalla2";
            this.Pantalla2.Size = new System.Drawing.Size(161, 83);
            this.Pantalla2.TabIndex = 1;
            this.Pantalla2.Text = "Pantalla 2";
            this.Pantalla2.UseVisualStyleBackColor = true;
            this.Pantalla2.Click += new System.EventHandler(this.Pantalla2_Click);
            // 
            // Pantalla4
            // 
            this.Pantalla4.Location = new System.Drawing.Point(309, 163);
            this.Pantalla4.Name = "Pantalla4";
            this.Pantalla4.Size = new System.Drawing.Size(161, 83);
            this.Pantalla4.TabIndex = 2;
            this.Pantalla4.Text = "Pantalla 4";
            this.Pantalla4.UseVisualStyleBackColor = true;
            this.Pantalla4.Click += new System.EventHandler(this.Pantalla4_Click);
            // 
            // Pantalla3
            // 
            this.Pantalla3.Location = new System.Drawing.Point(57, 163);
            this.Pantalla3.Name = "Pantalla3";
            this.Pantalla3.Size = new System.Drawing.Size(161, 83);
            this.Pantalla3.TabIndex = 3;
            this.Pantalla3.Text = "Pantalla 3";
            this.Pantalla3.UseVisualStyleBackColor = true;
            this.Pantalla3.Click += new System.EventHandler(this.Pantalla3_Click);
            // 
            // Menu_Trasplante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(561, 301);
            this.Controls.Add(this.Pantalla3);
            this.Controls.Add(this.Pantalla4);
            this.Controls.Add(this.Pantalla2);
            this.Controls.Add(this.Pantalla1);
            this.Name = "Menu_Trasplante";
            this.Text = "Menu_Trasplante";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Pantalla1;
        private System.Windows.Forms.Button Pantalla2;
        private System.Windows.Forms.Button Pantalla4;
        private System.Windows.Forms.Button Pantalla3;
    }
}