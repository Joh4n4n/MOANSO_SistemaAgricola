using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmMantenedorTratamiento : Form
    {
        public FrmMantenedorTratamiento()
        {
            InitializeComponent();
            dgvTratamiento.RowsAdded += Listado_RowsChanged;
            dgvTratamiento.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvTratamiento.Rows.Count == 0;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            cboModuloIncidencia.SelectedIndex = -1;
            txtTratamiento.Clear();
            txtProductos.Clear();
            cboModuloIncidencia.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnGuardarPropuesto_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboModuloIncidencia.SelectedIndex = -1;
            txtTratamiento.Clear();
            txtProductos.Clear();
            cboModuloIncidencia.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
