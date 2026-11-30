using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    public partial class Menu_Seguimiento : Form
    {
        public Menu_Seguimiento()
        {
            InitializeComponent();
        }

        private void Desviaciones_Click(object sender, EventArgs e)
        {
            SeguiDesviaciones seguiDesviaciones = new SeguiDesviaciones();
            seguiDesviaciones.FormClosed += (s, args) => this.Close();
            seguiDesviaciones.Show();
            this.Hide();
        }

        private void Evaluacion_Click(object sender, EventArgs e)
        {
            SeguiEvaluacion evaluacion = new SeguiEvaluacion();
            evaluacion.FormClosed += (s, args) => this.Close();
            evaluacion.Show();
            this.Hide();
        }

        private void MantenedorModulo_Click(object sender, EventArgs e)
        {
            SeguiModuloMantenedor mantenedorModulo = new SeguiModuloMantenedor();
            mantenedorModulo.FormClosed += (s, args) => this.Close();
            mantenedorModulo.Show();
            this.Hide();
        }

        private void MantenedorPlanta_Click(object sender, EventArgs e)
        {
            SeguiPlantaMantenedor mantenedorPlanta = new SeguiPlantaMantenedor();
            mantenedorPlanta.FormClosed += (s, args) => this.Close();
            mantenedorPlanta.Show();
            this.Hide();
        }

        private void Programacion_Click(object sender, EventArgs e)
        {
            SeguiProgramacion programacion = new SeguiProgramacion();
            programacion.FormClosed += (s, args) => this.Close();
            programacion.Show();
            this.Hide();
        }
    }
}
