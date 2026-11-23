using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmSeguimientoEvolucion : Form
    {
        public FrmSeguimientoEvolucion()
        {
            InitializeComponent();
            dgvAplicación.RowsAdded += Listado_RowsChanged;
            dgvAplicación.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvAplicación.Rows.Count == 0;
        }

        private void btnRegistrarEvolucion_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnGuardarResultado_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnSolicitarNuevaEvaluacion_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboAplicacion.SelectedIndex = -1;
            txtEvolucion.Clear();
            cboRecuperada.SelectedIndex = -1;
            txtResultadoFinal.Clear();
            cboAplicacion.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
