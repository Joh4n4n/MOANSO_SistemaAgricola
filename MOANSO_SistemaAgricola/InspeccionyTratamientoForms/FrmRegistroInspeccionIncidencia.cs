using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmRegistroInspeccionIncidencia : Form
    {
        public FrmRegistroInspeccionIncidencia()
        {
            InitializeComponent();
            dgvMódulo.RowsAdded += Listado_RowsChanged;
            dgvMódulo.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvMódulo.Rows.Count == 0;
        }

        private void btnRegistrarHallazgos_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnRegistrarIncidencia_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnRegistrarBuenEstado_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboModulo.SelectedIndex = -1;
            txtHallazgo.Clear();
            cboHayIncidencia.SelectedIndex = -1;
            cboModulo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
