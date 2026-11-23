using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmRegistroEstadoMuestras : Form
    {
        public FrmRegistroEstadoMuestras()
        {
            InitializeComponent();
            dgvMódulo.RowsAdded += Listado_RowsChanged;
            dgvMódulo.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvMódulo.Rows.Count == 0;
        }

        private void btnRegistrarEstado_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnRegistrarMuestras_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCorregirDatos_Click(object sender, EventArgs e)
        {
            txtEstadoObservado.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtEstadoObservado.Clear();
            txtAreaDano.Clear();
            txtMuestras.Clear();
            txtEstadoObservado.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmRegistroEstadoMuestras_Load(object sender, EventArgs e)
        {

        }
    }
}
