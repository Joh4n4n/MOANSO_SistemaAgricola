using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmFichaModulo : Form
    {
        public FrmFichaModulo()
        {
            InitializeComponent();
            dgvMódulo.RowsAdded += Listado_RowsChanged;
            dgvMódulo.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvMódulo.Rows.Count == 0;
        }

        private void btnConsultarFicha_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnRegistrarObservaciones_Click(object sender, EventArgs e)
        {
            FitosanidadUi.AbrirPantalla(this, new FrmRegistroEstadoMuestras());
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
