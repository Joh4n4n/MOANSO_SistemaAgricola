using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmConsultaModulos : Form
    {
        public FrmConsultaModulos()
        {
            InitializeComponent();
            dgvMódulo.RowsAdded += Listado_RowsChanged;
            dgvMódulo.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvMódulo.Rows.Count == 0;
        }

        private void btnConsultarModulos_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnVerFicha_Click(object sender, EventArgs e)
        {
            FitosanidadUi.AbrirPantalla(this, new FrmFichaModulo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
