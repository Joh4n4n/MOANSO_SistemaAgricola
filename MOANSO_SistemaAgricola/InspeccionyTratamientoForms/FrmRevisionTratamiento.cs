using System;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class FrmRevisionTratamiento : Form
    {
        public FrmRevisionTratamiento()
        {
            InitializeComponent();
            dgvTratamiento.RowsAdded += Listado_RowsChanged;
            dgvTratamiento.RowsRemoved += Listado_RowsChanged;
        }

        private void Listado_RowsChanged(object sender, EventArgs e)
        {
            lblSinRegistros.Visible = dgvTratamiento.Rows.Count == 0;
        }

        private void btnConsultarPropuesta_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnSolicitarAjustes_Click(object sender, EventArgs e)
        {
            if (cboAdecuado.SelectedItem as string == "No")
                FitosanidadUi.AbrirPantalla(this, new FrmSolicitudCorreccion());
        }

        private void cboAdecuado_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSolicitarAjustes.Enabled = cboAdecuado.SelectedItem as string == "No";
        }

        private void btnAprobarTratamiento_Click(object sender, EventArgs e)
        {
            // Integración pendiente: requiere registros reales o servicios fuera del alcance del frontend.
            // El botón permanece deshabilitado; no simular guardados, aprobaciones ni comunicaciones.
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboAdecuado.SelectedIndex = -1;
            cboAdecuado.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
