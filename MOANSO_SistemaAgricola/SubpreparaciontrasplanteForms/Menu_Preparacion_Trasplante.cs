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
    public partial class Menu_Preparacion_Trasplante : Form
    {
        public Menu_Preparacion_Trasplante()
        {
            InitializeComponent();
        }

        private void InformeDeEstado_Click(object sender, EventArgs e)
        {
            frmInformeEstado informeEstado = new frmInformeEstado();
            informeEstado.FormClosed += (s, args) => this.Close();
            informeEstado.Show();
            this.Hide();
        }

        private void MantenedorHerramienta_Click(object sender, EventArgs e)
        {
            frmMantenedorHerramienta mantenedorHerramienta = new frmMantenedorHerramienta();    
            mantenedorHerramienta.FormClosed += (s, args) => this.Close();
            mantenedorHerramienta.Show();
            this.Hide();
        }

        private void MantenedorMaquinaria_Click(object sender, EventArgs e)
        {
            frmMantenedorMaquinaria mantenedorMaquinaria = new frmMantenedorMaquinaria();
            mantenedorMaquinaria.FormClosed += (s, args) => this.Close();
            mantenedorMaquinaria.Show();
            this.Hide();
        }

        private void MantenedorModulo_Click(object sender, EventArgs e)
        {
            frmMantenedorModuloTurno mantenedorModuloTurno = new frmMantenedorModuloTurno();
            mantenedorModuloTurno.FormClosed += (s, args) => this.Close();
            mantenedorModuloTurno.Show();
            this.Hide();
        }

        private void OredenDeTrasplante_Click(object sender, EventArgs e)
        {
            frmOrdenTrasplante ordenTrasplante = new frmOrdenTrasplante();
            ordenTrasplante.FormClosed += (s, args) => this.Close();
            ordenTrasplante.Show();
            this.Hide();
        }

        private void SolicitudDeRecursos_Click(object sender, EventArgs e)
        {
            frmSolicitudRecurso solicitudRecurso = new frmSolicitudRecurso();
            solicitudRecurso.FormClosed += (s, args) => this.Close();
            solicitudRecurso.Show();
            this.Hide();
        }
    }
}
