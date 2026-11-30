using CapaEntidad.SubinspeccionyTratamiento;
using CapaLogica.log_subinspeccionytratamiento;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.InspeccionyTratamientoForms
{
    public partial class AplicacionTratamientoForms : Form
    {
        private List<Tratamiento> _listaTratamientos = new List<Tratamiento>();
        public AplicacionTratamientoForms()
        {
            InitializeComponent();
            Load += AplicacionTratamientoForms_Load;
        }
        private void AplicacionTratamientoForms_Load(object sender, EventArgs e)
        {
            dtpDesdeApliInspec.Value = DateTime.Now.AddDays(-30);
            dtpHastaApliInspec.Value = DateTime.Now;
            dtpFechaAplicacionTrataInspc.Value = DateTime.Now;

            txTratamiSelecInspc.ReadOnly = true;
            txModuloDetaInspec.ReadOnly = true;
            txDiagnosticoDetaInspc.ReadOnly = true;

            CargarCombos();
            CargarTratamientosPendientes();
        }

        private void CargarCombos()
        {
            try
            {
                // Cargar catálogo de productos activos
                var productos = logProductoAplicar.Instancia.ListarProductos()
                    .Where(p => p.activo == "Activo")
                    .ToList();

                cbProductoApliInspc.DataSource = productos;
                cbProductoApliInspc.DisplayMember = "nombreProducto";
                cbProductoApliInspc.ValueMember = "idProducto";
                cbProductoApliInspc.SelectedIndex = -1;

                // Estados de aplicación
                cbEstadoApliiInspc.Items.Clear();
                cbEstadoApliiInspc.Items.Add("Aplicado Parcialmente");
                cbEstadoApliiInspc.Items.Add("Aplicado Totalmente");
                cbEstadoApliiInspc.Items.Add("Pendiente de Reaplicación");
                cbEstadoApliiInspc.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarTratamientosPendientes()
        {
            try
            {
                DateTime desde = dtpDesdeApliInspec.Value.Date;
                DateTime hasta = dtpHastaApliInspec.Value.Date.AddDays(1).AddTicks(-1);

                _listaTratamientos = logTratamiento.Instancia.ListarTratamientos()
                    .Where(t => t.activo == "Activo"
                             && t.fechaRegistro >= desde
                             && t.fechaRegistro <= hasta)
                    .ToList();

                dtgvTratamiListoInspc.DataSource = null;
                dtgvTratamiListoInspc.DataSource = _listaTratamientos;
                dtgvTratamiListoInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dtgvTratamiListoInspc.ReadOnly = true;
                dtgvTratamiListoInspc.AllowUserToAddRows = false;

                if (dtgvTratamiListoInspc.Columns.Contains("idTratamiento"))
                    dtgvTratamiListoInspc.Columns["idTratamiento"].HeaderText = "ID Tratamiento";
                if (dtgvTratamiListoInspc.Columns.Contains("idModulo"))
                    dtgvTratamiListoInspc.Columns["idModulo"].HeaderText = "Módulo";
                if (dtgvTratamiListoInspc.Columns.Contains("fechaRegistro"))
                    dtgvTratamiListoInspc.Columns["fechaRegistro"].HeaderText = "Fecha";
                if (dtgvTratamiListoInspc.Columns.Contains("diagnosticoGeneral"))
                    dtgvTratamiListoInspc.Columns["diagnosticoGeneral"].HeaderText = "Diagnóstico";
                if (dtgvTratamiListoInspc.Columns.Contains("activo"))
                    dtgvTratamiListoInspc.Columns["activo"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar tratamientos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBuscarTrataInspc_Click(object sender, EventArgs e)
        {
            if (dtpDesdeApliInspec.Value.Date > dtpHastaApliInspec.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarTratamientosPendientes();
        }

        private void btnRegistrarApliTraInspc_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txTratamiSelecInspc.Text, out int idTratamiento) || idTratamiento <= 0)
                {
                    MessageBox.Show("Seleccione primero un tratamiento de la tabla superior.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbProductoApliInspc.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un producto a aplicar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbProductoApliInspc.Focus();
                    return;
                }

                if (!decimal.TryParse(txDosisaplicadoInspc.Text.Trim(), out decimal dosis) || dosis <= 0)
                {
                    MessageBox.Show("Ingrese una dosis aplicada válida y mayor a cero.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txDosisaplicadoInspc.Focus();
                    return;
                }

                AplicacionTratamiento obj = new AplicacionTratamiento
                {
                    idTratamiento = idTratamiento,
                    idProducto = Convert.ToInt32(cbProductoApliInspc.SelectedValue),
                    fechaAplicacion = dtpFechaAplicacionTrataInspc.Value,
                    dosisAplicada = dosis,
                    observaciones = string.Empty,
                    estadoAplicacion = cbEstadoApliiInspc.SelectedItem?.ToString() ?? "Aplicado Totalmente"
                };

                if (logAplicacionTratamiento.Instancia.RegistrarAplicacion(obj, out string mensaje))
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarTratamientosPendientes();
                }
                else
                {
                    MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la aplicación: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarTrataApliInspc_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txTratamiSelecInspc.Clear();
            txModuloDetaInspec.Clear();
            txDiagnosticoDetaInspc.Clear();
            cbProductoApliInspc.SelectedIndex = -1;
            txDosisaplicadoInspc.Clear();
            dtpFechaAplicacionTrataInspc.Value = DateTime.Now;
            cbEstadoApliiInspc.SelectedIndex = 1;
        }

        private void btnProductosApliTrataInspc_Click(object sender, EventArgs e)
        {
            using (ProductoAplicarForms frm = new ProductoAplicarForms())
            {
                frm.ShowDialog();
            }

            // Recargar el combo de productos por si se agregó uno nuevo en el mantenedor
            CargarCombos();
        }

        private void dtgvTratamiListoInspc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dtgvTratamiListoInspc.Rows[e.RowIndex].DataBoundItem as Tratamiento;
            if (fila == null) return;

            txTratamiSelecInspc.Text = fila.idTratamiento.ToString();
            txModuloDetaInspec.Text = fila.idModulo.ToString();
            txDiagnosticoDetaInspc.Text = fila.diagnosticoGeneral;
        }
    }
}
