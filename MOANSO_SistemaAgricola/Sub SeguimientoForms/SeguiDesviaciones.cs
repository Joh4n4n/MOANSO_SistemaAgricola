using CapaEntidad;
using CapaEntidad.Sub_Seguimiento;
using CapaLogica.log_Sub_Seguimiento;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    public partial class SeguiDesviaciones : Form
    {
        public SeguiDesviaciones()
        {
            InitializeComponent();
            Load += SeguiDesviaciones_Load;
        }

        private void SeguiDesviaciones_Load(object sender, EventArgs e)
        {
            CargarTiposIncidencia();
            CargarEvaluaciones();
            ListarDesviaciones();
            LimpiarCampos();
        }

        private void CargarTiposIncidencia()
        {
            try
            {
                List<TipoIncidencia> listaTipos = logTipoIncidenciaSeguimiento.Instancia.ListarTiposIncidencia();

                listaTipos = listaTipos.FindAll(t => string.Equals(t.activoTipo, "Activo", StringComparison.OrdinalIgnoreCase));

                cbtipoInci.DataSource = null;
                cbtipoInci.DisplayMember = "NombreTipo";
                cbtipoInci.ValueMember = "IdTipoIncidencia";
                cbtipoInci.DataSource = listaTipos;
                cbtipoInci.SelectedIndex = cbtipoInci.Items.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de incidencia: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEvaluaciones()
        {
            try
            {
                List<EntEvaluacionModulo> listaEval = logEvaluacionModuloSeguimiento.Instancia.ListarEvaluacionesRecientes();

                cbEvaluacionDesvia.DataSource = null;
                cbEvaluacionDesvia.DisplayMember = "idEvaluacion";
                cbEvaluacionDesvia.ValueMember = "idEvaluacion";
                cbEvaluacionDesvia.DataSource = listaEval;
                cbEvaluacionDesvia.SelectedIndex = cbEvaluacionDesvia.Items.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar evaluaciones: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListarDesviaciones()
        {
            try
            {
                dtgvSeguiDesviaciones.DataSource = null;
                dtgvSeguiDesviaciones.DataSource = logDesviacionesSeguimiento.Instancia.ListarDesviaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar desviaciones: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            if (cbEvaluacionDesvia.SelectedIndex == -1 || cbEvaluacionDesvia.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una evaluación asociada.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbEvaluacionDesvia.Focus();
                return false;
            }

            if (cbtipoInci.SelectedIndex == -1 || cbtipoInci.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de incidencia.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbtipoInci.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txDescrip.Text))
            {
                MessageBox.Show("Debe ingresar una descripción para la desviación.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txDescrip.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            cbEvaluacionDesvia.SelectedIndex = cbEvaluacionDesvia.Items.Count > 0 ? 0 : -1;
            cbtipoInci.SelectedIndex = cbtipoInci.Items.Count > 0 ? 0 : -1;
            dtpFechaDesvi.Value = DateTime.Now;
            txDescrip.Clear();
            cbEvaluacionDesvia.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Desviacion nuevaDesviacion = new Desviacion
                {
                    IdEvaluacion = Convert.ToInt32(cbEvaluacionDesvia.SelectedValue),
                    IdTipoIncidencia = Convert.ToInt32(cbtipoInci.SelectedValue),
                    fecRegistro = dtpFechaDesvi.Value,
                    Descripcion = txDescrip.Text.Trim()
                };

                bool exito = logDesviacionesSeguimiento.Instancia.InsertarDesviacion(nuevaDesviacion);

                if (exito)
                {
                    MessageBox.Show("Desviación registrada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarDesviaciones();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                // Atrapa las validaciones de negocio que pusimos en logDesviacionesSeguimiento
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la desviación: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ListarDesviaciones();
        }

        private void btnRefrescarr_Click(object sender, EventArgs e)
        {
            if (cbtipoInci.SelectedValue == null)
            {
                ListarDesviaciones();
                return;
            }

            try
            {
                int idTipo = Convert.ToInt32(cbtipoInci.SelectedValue);
                dtgvSeguiDesviaciones.DataSource = null;
                dtgvSeguiDesviaciones.DataSource = logDesviacionesSeguimiento.Instancia.ListarDesviacionesPorTipo(idTipo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
