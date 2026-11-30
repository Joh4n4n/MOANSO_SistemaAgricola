using CapaEntidad;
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
    
    public partial class SeguiPlantaMantenedor : Form
    {
        private int idPlantaSeleccionada = 0;
        public SeguiPlantaMantenedor()
        {
            InitializeComponent();
            Load += SeguiPlantaMantenedor_Load;
        }
        private void SeguiPlantaMantenedor_Load(object sender, EventArgs e)
        {
            CargarEstados();
            ListarPlantas();
            LimpiarCampos();
        }

        private void CargarEstados()
        {
            cbEstadoMant.Items.Clear();
            cbEstadoMant.Items.Add("Activo");
            cbEstadoMant.Items.Add("Inactivo");
            cbEstadoMant.SelectedIndex = 0;
        }

        private void ListarPlantas()
        {
            try
            {
                dgvMantPlantListado.DataSource = null;
                dgvMantPlantListado.DataSource = logPlantaSeguimiento.Instancia.ListarPlantas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar las plantas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnNuevoMantPlant_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Planta pl = new Planta
                {
                    codigoPlanta = txCodigoPlantaMant.Text.Trim(),
                    NombreComun = txNombreComunMant.Text.Trim(),
                    Variedad = txVariedadMant.Text.Trim(),
                    Activo = cbEstadoMant.SelectedItem?.ToString() ?? "Activo"
                };

                bool exito = logPlantaSeguimiento.Instancia.InsertarPlanta(pl);

                if (exito)
                {
                    MessageBox.Show("Planta registrada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarPlantas();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la planta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarMantPlant_Click(object sender, EventArgs e)
        {
            if (idPlantaSeleccionada <= 0)
            {
                MessageBox.Show("Selecciona una planta de la lista para editar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                Planta pl = new Planta
                {
                    idPlanta = idPlantaSeleccionada,
                    codigoPlanta = txCodigoPlantaMant.Text.Trim(),
                    NombreComun = txNombreComunMant.Text.Trim(),
                    Variedad = txVariedadMant.Text.Trim(),
                    Activo = cbEstadoMant.SelectedItem?.ToString() ?? "Activo"
                };

                bool exito = logPlantaSeguimiento.Instancia.EditarPlanta(pl);

                if (exito)
                {
                    MessageBox.Show("Planta actualizada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarPlantas();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar la planta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInhabilitarMantPlant_Click(object sender, EventArgs e)
        {
            if (idPlantaSeleccionada <= 0)
            {
                MessageBox.Show("Selecciona una planta de la lista para inhabilitar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que deseas inhabilitar esta planta?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                bool exito = logPlantaSeguimiento.Instancia.InhabilitarPlanta(idPlantaSeleccionada);

                if (exito)
                {
                    MessageBox.Show("Planta inhabilitada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarPlantas();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inhabilitar la planta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarMantPlant_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ListarPlantas();
        }

        private void btnBuscarPlant_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txBuscarporCodigoPlant.Text.Trim();

                dgvMantPlantListado.DataSource = null;
                if (string.IsNullOrEmpty(codigo))
                {
                    dgvMantPlantListado.DataSource = logPlantaSeguimiento.Instancia.ListarPlantas();
                }
                else
                {
                    dgvMantPlantListado.DataSource = logPlantaSeguimiento.Instancia.BuscarPlantaPorCodigo(codigo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar planta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMantPlantListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvMantPlantListado.Rows[e.RowIndex];

            idPlantaSeleccionada = Convert.ToInt32(fila.Cells["idPlanta"].Value);
            txCodigoPlantaMant.Text = fila.Cells["codigoPlanta"].Value?.ToString() ?? string.Empty;
            txNombreComunMant.Text = fila.Cells["NombreComun"].Value?.ToString() ?? string.Empty;
            txVariedadMant.Text = fila.Cells["Variedad"].Value?.ToString() ?? string.Empty;

            string estado = fila.Cells["Activo"].Value?.ToString() ?? "Activo";
            cbEstadoMant.SelectedItem = cbEstadoMant.Items.Contains(estado) ? estado : "Activo";

            btnNuevoMantPlant.Enabled = false;
            btnEditarMantPlant.Enabled = true;
            btnInhabilitarMantPlant.Enabled = true;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txCodigoPlantaMant.Text))
            {
                MessageBox.Show("Ingresa el código de la planta.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txCodigoPlantaMant.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txNombreComunMant.Text))
            {
                MessageBox.Show("Ingresa el nombre común de la planta.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txNombreComunMant.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idPlantaSeleccionada = 0;
            txCodigoPlantaMant.Clear();
            txNombreComunMant.Clear();
            txVariedadMant.Clear();
            txBuscarporCodigoPlant.Clear();
            cbEstadoMant.SelectedIndex = 0;

            btnNuevoMantPlant.Enabled = true;
            btnEditarMantPlant.Enabled = false;
            btnInhabilitarMantPlant.Enabled = false;

            txCodigoPlantaMant.Focus();
        }
    }
}
