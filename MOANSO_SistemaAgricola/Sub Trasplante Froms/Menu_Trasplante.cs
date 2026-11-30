using MOANSO_SistemaAgricola.Sub_TrasplanteFroms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.Sub_Trasplante_Froms
{
    public partial class Menu_Trasplante : Form
    {
        public Menu_Trasplante()
        {
            InitializeComponent();
        }

        private void Pantalla1_Click(object sender, EventArgs e)
        {
            Pantalla1 pantalla1 = new Pantalla1();
            pantalla1.FormClosed += (s, args) => this.Close();
            pantalla1.Show();
            this.Hide();
        }

        private void Pantalla2_Click(object sender, EventArgs e)
        {
            Pantalla2 pantalla2 = new Pantalla2();
            pantalla2.FormClosed += (s, args) => this.Close();
            pantalla2.Show();
            this.Hide();
        }

        private void Pantalla3_Click(object sender, EventArgs e)
        {
            Pantalla3 pantalla3 = new Pantalla3();
            pantalla3.FormClosed += (s, args) => this.Close();
            pantalla3.Show();
            this.Hide();
        }

        private void Pantalla4_Click(object sender, EventArgs e)
        {
            Pantalla4 pantalla4 = new Pantalla4();
            pantalla4.FormClosed += (s, args) => this.Close();
            pantalla4.Show();
            this.Hide();
        }
    }
}
