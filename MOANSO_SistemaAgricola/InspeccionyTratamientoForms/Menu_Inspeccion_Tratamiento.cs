using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.InspeccionyTratamientoForms
{
    public partial class Menu_Inspeccion_Tratamiento : Form
    {
        public Menu_Inspeccion_Tratamiento()
        {
            InitializeComponent();
        }

        private void AjusteTratamiento_Click(object sender, EventArgs e)
        {
            AjusteTratamientoForms ajusteTratamientoForm = new AjusteTratamientoForms();
            ajusteTratamientoForm.FormClosed += (s, args) => this.Close();
            ajusteTratamientoForm.Show();
            this.Hide();
        }

        private void AplicacionTratamiento_Click(object sender, EventArgs e)
        {
            AplicacionTratamientoForms aplicacionTratamientoForm = new AplicacionTratamientoForms();
            aplicacionTratamientoForm.FormClosed += (s, args) => this.Close();
            aplicacionTratamientoForm.Show();
            this.Hide();
        }

        private void AreaConDaño_Click(object sender, EventArgs e)
        {
            MuestraAreaDanoForms areaConDanoForm = new MuestraAreaDanoForms();  
            areaConDanoForm.FormClosed += (s, args) => this.Close();
            areaConDanoForm.Show();
            this.Hide();
        }

        private void PlagaEnfermedadDaño_Click(object sender, EventArgs e)
        {
            PlagaEnfermedadDanoForms plagaEnfermedadDanoForm = new PlagaEnfermedadDanoForms();
            plagaEnfermedadDanoForm.FormClosed += (s, args) => this.Close();
            plagaEnfermedadDanoForm.Show();
            this.Hide();
        }

        private void ProductoAplicar_Click(object sender, EventArgs e)
        {
            ProductoAplicarForms productoAplicarForm = new ProductoAplicarForms();
            productoAplicarForm.FormClosed += (s, args) => this.Close();
            productoAplicarForm.Show();
            this.Hide();
        }

        private void Tratamiento_Click(object sender, EventArgs e)
        {
            TratamientoForms tratamientoForm = new TratamientoForms();
            tratamientoForm.FormClosed += (s, args) => this.Close();
            tratamientoForm.Show();
            this.Hide();
        }
    }
}
