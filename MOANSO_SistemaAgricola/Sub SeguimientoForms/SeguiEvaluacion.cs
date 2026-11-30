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
    public partial class SeguiEvaluacion : Form
    {
        public SeguiEvaluacion()
        {
            InitializeComponent();
            Load += SeguiEvaluacion_Load;
        }

        private void SeguiEvaluacion_Load(object sender, EventArgs e)
        {
            CargarProgramaciones();
            ListarEvaluacionesRecientes();
            LimpiarCampos();
        }

        private void CargarProgramaciones()
        {
            try
            {
                var listaProg = logProgramacionSeguimiento.Instancia.ListarProgramacion();
                cbSeleccionarPro.DataSource = null;
                cbSeleccionarPro.DisplayMember = "IdProgramacion";
                cbSeleccionarPro.ValueMember = "IdProgramacion";
                cbSeleccionarPro.DataSource = listaProg;
                cbSeleccionarPro.SelectedIndex = cbSeleccionarPro.Items.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar programaciones: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListarEvaluacionesRecientes()
        {
            try
            {
                dtgvEvaluacionModelo.DataSource = null;
                dtgvEvaluacionModelo.DataSource =
                    logEvaluacionModuloSeguimiento.Instancia.ListarEvaluacionesRecientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar evaluaciones recientes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int evaluadas, out int afectadas, out int perdidas))
                return;

            try
            {
                EntEvaluacionModulo eval = new EntEvaluacionModulo
                {
                    idProgramacion = Convert.ToInt32(cbSeleccionarPro.SelectedValue),
                    PlantasEvaluadas = evaluadas,
                    PlantasAfectadas = afectadas,
                    Perdidas = perdidas,
                    observaciones = txCarac.Text.Trim()
                };

                bool exito = logEvaluacionModuloSeguimiento.Instancia.InsertarEvaluacion(eval);

                if (exito)
                {
                    MessageBox.Show("Evaluación registrada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarEvaluacionesRecientes();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la evaluación: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out int evaluadas, out int afectadas, out int perdidas)
        {
            evaluadas = 0;
            afectadas = 0;
            perdidas = 0;

            if (cbSeleccionarPro.SelectedIndex == -1 || cbSeleccionarPro.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una programación.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbSeleccionarPro.Focus();
                return false;
            }

            if (!int.TryParse(txPlantasEva.Text.Trim(), out evaluadas) || evaluadas <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida de plantas evaluadas (mayor que 0).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPlantasEva.Focus();
                return false;
            }

            if (!int.TryParse(txPlantasAfec.Text.Trim(), out afectadas) || afectadas < 0)
            {
                MessageBox.Show("Ingresa una cantidad válida de plantas afectadas.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPlantasAfec.Focus();
                return false;
            }

            if (!int.TryParse(txPerdidas.Text.Trim(), out perdidas) || perdidas < 0)
            {
                MessageBox.Show("Ingresa una cantidad válida de pérdidas.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPerdidas.Focus();
                return false;
            }

            if (afectadas > evaluadas)
            {
                MessageBox.Show("Las plantas afectadas no pueden superar a las plantas evaluadas.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txPlantasAfec.Focus();
                return false;
            }

            return true;
        }



        private void btnLimpiarModelo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnMantenedorPlanta_Click(object sender, EventArgs e)
        {
            using (SeguiPlantaMantenedor frm = new SeguiPlantaMantenedor())
            {
                frm.ShowDialog();
            }

            
        }

        private void LimpiarCampos()
        {
            cbSeleccionarPro.SelectedIndex = cbSeleccionarPro.Items.Count > 0 ? 0 : -1;
            txPlantasEva.Clear();
            txPlantasAfec.Clear();
            txPerdidas.Clear();
            txCarac.Clear();
            cbSeleccionarPro.Focus();
        }
    }
}
