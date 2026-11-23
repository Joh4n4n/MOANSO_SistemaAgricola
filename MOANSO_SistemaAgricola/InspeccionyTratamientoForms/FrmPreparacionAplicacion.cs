using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmPreparacionAplicacion : Form
    {
        public FrmPreparacionAplicacion()
        {
            InitializeComponent();
            dgvTratamiento.RowsAdded += Listado_RowsChanged;
            dgvTratamiento.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvTratamiento.Rows.Count == 0;
        }

        private void btnSolicitarProductos_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnRegistrarPreparacion_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboTratamiento.SelectedIndex = -1;
            txtProductos.Clear();
            txtEquipos.Clear();
            cboTratamiento.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
