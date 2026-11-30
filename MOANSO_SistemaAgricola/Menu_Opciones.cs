using MOANSO_SistemaAgricola.InspeccionyTratamientoForms;
using MOANSO_SistemaAgricola.Sub_SeguimientoForms;
using MOANSO_SistemaAgricola.Sub_Trasplante_Froms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.SubpreparaciontrasplanteForms
{
    public partial class Menu_Opciones : Form
    {
        public Menu_Opciones()
        {
            InitializeComponent();
        }

        private void PreparacionDeTraplante_Click(object sender, EventArgs e)
        {
            Menu_Preparacion_Trasplante menu_Preparacion_Trasplante = new Menu_Preparacion_Trasplante();

            // Cierra toda la aplicación si el usuario cierra la segunda ventana
            menu_Preparacion_Trasplante.FormClosed += (s, args) => this.Close();

            menu_Preparacion_Trasplante.Show();
            this.Hide();
        }
                

        private void Trasplante_Click(object sender, EventArgs e)
        {
            Menu_Trasplante menu_Trasplante = new Menu_Trasplante();

            menu_Trasplante.FormClosed += (s, args) => this.Close();
           
            menu_Trasplante.Show();
            this.Hide();

        }

        private void Seguimiento_Click(object sender, EventArgs e)
        {
            Menu_Seguimiento menu_Seguimiento = new Menu_Seguimiento();
            menu_Seguimiento.FormClosed += (s, args) => this.Close();
            menu_Seguimiento.Show();
            this.Hide();
        }

        private void InspeccionYTratamiento_Click(object sender, EventArgs e)
        {
            Menu_Inspeccion_Tratamiento menu_Inspeccion_Tratamiento = new Menu_Inspeccion_Tratamiento();
            menu_Inspeccion_Tratamiento.FormClosed += (s, args) => this.Close();
            menu_Inspeccion_Tratamiento.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
