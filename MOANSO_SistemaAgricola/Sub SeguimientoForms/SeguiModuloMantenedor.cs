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
    public partial class SeguiModuloMantenedor : Form
    {
        private int idModuloSeleccionado = 0;
        public SeguiModuloMantenedor()
        {
            InitializeComponent();
            Load += SeguiModuloMantenedor_Load;
        }
        private void SeguiModuloMantenedor_Load(object sender, EventArgs e)
        {
            CargarZonasAgricolas();
            CargarEstados();
            ListarModulos();
            LimpiarCampos();
        }

        private void CargarZonasAgricolas()
        {
            cbZonaAgricola.Items.Clear();
            cbZonaAgricola.Items.Add("Virú");
            cbZonaAgricola.Items.Add("Chao");
            cbZonaAgricola.Items.Add("Moche");
            cbZonaAgricola.Items.Add("Paiján");
            cbZonaAgricola.SelectedIndex = -1;
        }

        private void CargarEstados()
        {
            cbEstado.Items.Clear();
            cbEstado.Items.Add("Activo");
            cbEstado.Items.Add("Inactivo");
            cbEstado.SelectedIndex = 0;
        }

        private void ListarModulos()
        {
            try
            {
                dgvMantModulo.DataSource = null;
                dgvMantModulo.DataSource = logModuloSeguimiento.Instancia.ListarModulos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar los módulos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoModu_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Modulo mod = new Modulo
                {
                    Codigo = txCodiModulo.Text.Trim(),
                    NombreModulo = txNombreMo.Text.Trim(),
                    ZonaAgricola = cbZonaAgricola.SelectedItem?.ToString() ?? cbZonaAgricola.Text.Trim(),
                    activo = cbEstado.SelectedItem?.ToString() ?? "Activo"
                };

                bool exito = logModuloSeguimiento.Instancia.InsertarModulo(mod);

                if (exito)
                {
                    MessageBox.Show("Módulo registrado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarModulos();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el módulo: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarMo_Click(object sender, EventArgs e)
        {
            if (idModuloSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un módulo de la lista para editar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                Modulo mod = new Modulo
                {
                    idModulo = idModuloSeleccionado,
                    Codigo = txCodiModulo.Text.Trim(),
                    NombreModulo = txNombreMo.Text.Trim(),
                    ZonaAgricola = cbZonaAgricola.SelectedItem?.ToString() ?? cbZonaAgricola.Text.Trim(),
                    activo = cbEstado.SelectedItem?.ToString() ?? "Activo"
                };

                bool exito = logModuloSeguimiento.Instancia.EditarModulo(mod);

                if (exito)
                {
                    MessageBox.Show("Módulo actualizado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarModulos();
                    LimpiarCampos();
                }
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(aex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar el módulo: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnElimiMo_Click(object sender, EventArgs e)
        {
            if (idModuloSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un módulo de la lista para inhabilitar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que deseas inhabilitar este módulo?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                bool exito = logModuloSeguimiento.Instancia.InhabilitarModulo(idModuloSeleccionado);

                if (exito)
                {
                    MessageBox.Show("Módulo inhabilitado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListarModulos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inhabilitar el módulo: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarModu_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ListarModulos();
        }

        private void btnBuscarModulo_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txBuscarporCodigoo.Text.Trim();
                List<Modulo> lista = logModuloSeguimiento.Instancia.ListarModulos();

                if (!string.IsNullOrEmpty(codigo))
                {
                    lista = lista.FindAll(m =>
                        m.Codigo != null &&
                        m.Codigo.IndexOf(codigo, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                dgvMantModulo.DataSource = null;
                dgvMantModulo.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar módulo: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMantModulo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvMantModulo.Rows[e.RowIndex];

            idModuloSeleccionado = Convert.ToInt32(fila.Cells["idModulo"].Value);
            txCodiModulo.Text = fila.Cells["Codigo"].Value?.ToString() ?? string.Empty;
            txNombreMo.Text = fila.Cells["NombreModulo"].Value?.ToString() ?? string.Empty;

            string zona = fila.Cells["ZonaAgricola"].Value?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(zona) && !cbZonaAgricola.Items.Contains(zona))
                cbZonaAgricola.Items.Add(zona);
            cbZonaAgricola.SelectedItem = string.IsNullOrEmpty(zona) ? null : (object)zona;

            string estado = fila.Cells["activo"].Value?.ToString() ?? "Activo";
            cbEstado.SelectedItem = cbEstado.Items.Contains(estado) ? estado : "Activo";

            btnNuevoModu.Enabled = false;
            btnEditarMo.Enabled = true;
            btnElimiMo.Enabled = true;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txCodiModulo.Text))
            {
                MessageBox.Show("Ingresa el código del módulo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txCodiModulo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txNombreMo.Text))
            {
                MessageBox.Show("Ingresa el nombre del módulo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txNombreMo.Focus();
                return false;
            }

            if (cbZonaAgricola.SelectedIndex == -1 && string.IsNullOrWhiteSpace(cbZonaAgricola.Text))
            {
                MessageBox.Show("Selecciona o ingresa una zona agrícola.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbZonaAgricola.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idModuloSeleccionado = 0;
            txCodiModulo.Clear();
            txNombreMo.Clear();
            txBuscarporCodigoo.Clear();
            cbZonaAgricola.SelectedIndex = -1;
            cbEstado.SelectedIndex = 0;

            btnNuevoModu.Enabled = true;
            btnEditarMo.Enabled = false;
            btnElimiMo.Enabled = false;

            txCodiModulo.Focus();
        }
    }
}
