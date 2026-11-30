using CapaEntidad.SubinspeccionyTratamiento;
using CapaLogica.log_Sub_Seguimiento;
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
    public partial class TratamientoForms : Form
    {
        public TratamientoForms()
        {
            InitializeComponent();
            Load += TratamientoForms_Load;
        }

        private void TratamientoForms_Load(object sender, EventArgs e)
        {
            dtpFechaInspc.Value = DateTime.Now;
            ConfigurarGrillas();
            CargarCombos();
        }

        private void ConfigurarGrillas()
        {
            // Grilla de Plagas / Enfermedades / Daños detectados
            dtgPlagasInspc.Columns.Clear();
            dtgPlagasInspc.Columns.Add("idPlagaEnfermedad", "ID");
            dtgPlagasInspc.Columns.Add("codigo", "Código");
            dtgPlagasInspc.Columns.Add("nombre", "Nombre");
            dtgPlagasInspc.Columns.Add("categoria", "Categoría");
            dtgPlagasInspc.Columns.Add("severidad", "Severidad");
            dtgPlagasInspc.Columns["idPlagaEnfermedad"].Visible = false;
            dtgPlagasInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgPlagasInspc.AllowUserToAddRows = false;
            dtgPlagasInspc.ReadOnly = true;

            // Grilla de Productos a Aplicar
            dtgProductosInspc.Columns.Clear();
            dtgProductosInspc.Columns.Add("idProducto", "ID");
            dtgProductosInspc.Columns.Add("codigoProducto", "Código");
            dtgProductosInspc.Columns.Add("nombreProducto", "Nombre");
            dtgProductosInspc.Columns.Add("dosisPropuesta", "Dosis Propuesta");
            dtgProductosInspc.Columns["idProducto"].Visible = false;
            dtgProductosInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgProductosInspc.AllowUserToAddRows = false;
        }

        private void CargarCombos()
        {
            try
            {
                // 1. Cargar Módulos activos (ajusta el nombre de tu clase lógica de Seguimiento si difiere)
                var listaModulos = logModuloSeguimiento.Instancia.ListarModulos();
                cbModuloInspc.DataSource = listaModulos;
                cbModuloInspc.DisplayMember = "NombreModulo";
                cbModuloInspc.ValueMember = "idModulo";
                cbModuloInspc.SelectedIndex = cbModuloInspc.Items.Count > 0 ? 0 : -1;

                // 2. Cargar Desviaciones registradas (ajusta el nombre de tu clase lógica de Desviaciones si difiere)
                var listaDesviaciones = logDesviacionesSeguimiento.Instancia.ListarDesviaciones();
                cbDesviacionInspc.DataSource = listaDesviaciones;
                cbDesviacionInspc.DisplayMember = "Descripcion";
                cbDesviacionInspc.ValueMember = "IdDesviacion";
                cbDesviacionInspc.SelectedIndex = cbDesviacionInspc.Items.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar módulos o desviaciones: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Método auxiliar por si agregas una plaga desde un combo o selector
        public void AgregarPlagaAGrilla(PlagaEnfermedadDano plaga)
        {
            if (plaga == null) return;

            foreach (DataGridViewRow row in dtgPlagasInspc.Rows)
            {
                if (Convert.ToInt32(row.Cells["idPlagaEnfermedad"].Value) == plaga.idPlagaEnfermedad)
                {
                    MessageBox.Show("Esa plaga/enfermedad ya fue agregada.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            dtgPlagasInspc.Rows.Add(
                plaga.idPlagaEnfermedad,
                plaga.codigo,
                plaga.nombre,
                plaga.categoria,
                plaga.severidad
            );
        }

        // Método auxiliar por si agregas un producto desde un combo o selector
        public void AgregarProductoAGrilla(ProductoAplicar producto, string dosisPropuesta)
        {
            if (producto == null) return;

            foreach (DataGridViewRow row in dtgProductosInspc.Rows)
            {
                if (Convert.ToInt32(row.Cells["idProducto"].Value) == producto.idProducto)
                {
                    MessageBox.Show("Ese producto ya está en la lista.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            dtgProductosInspc.Rows.Add(
                producto.idProducto,
                producto.codigoProducto,
                producto.nombreProducto,
                dosisPropuesta
            );
        }
        private void btnGuardarInspc_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbModuloInspc.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un módulo.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbModuloInspc.Focus();
                    return;
                }

                if (cbDesviacionInspc.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un informe de desviación.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbDesviacionInspc.Focus();
                    return;
                }

                Tratamiento obj = new Tratamiento
                {
                    idModulo = Convert.ToInt32(cbModuloInspc.SelectedValue),
                    idDesviacion = Convert.ToInt32(cbDesviacionInspc.SelectedValue),
                    fechaRegistro = dtpFechaInspc.Value,
                    diagnosticoGeneral = txDiagnosticoInspc.Text.Trim(),
                    estadoverificacion = "Pendiente",
                    activo = "Activo",
                    plagas = dtgPlagasInspc.Rows.Cast<DataGridViewRow>().Select(row => new TratamientoPlaga
                    {
                        idPlagaEnfermedad = Convert.ToInt32(row.Cells["idPlagaEnfermedad"].Value)
                    }).ToList(),
                    productos = dtgProductosInspc.Rows.Cast<DataGridViewRow>().Select(row => new TratamientoProducto
                    {
                        idProducto = Convert.ToInt32(row.Cells["idProducto"].Value),
                        dosisPropuesta = row.Cells["dosisPropuesta"].Value?.ToString()
                    }).ToList()
                };

                if (logTratamiento.Instancia.RegistrarTratamiento(obj, out string mensaje))
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el tratamiento: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarInspc_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cbModuloInspc.SelectedIndex = cbModuloInspc.Items.Count > 0 ? 0 : -1;
            cbDesviacionInspc.SelectedIndex = cbDesviacionInspc.Items.Count > 0 ? 0 : -1;
            dtpFechaInspc.Value = DateTime.Now;
            txDiagnosticoInspc.Clear();
            dtgPlagasInspc.Rows.Clear();
            dtgProductosInspc.Rows.Clear();
        }

        private void btnPlagaInspc_Click(object sender, EventArgs e)
        {
            using (PlagaEnfermedadDanoForms frm = new PlagaEnfermedadDanoForms(modoSeleccion: true))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    AgregarPlagaAGrilla(frm.Seleccionada);
            }
        }

        private void btnProductosInspc_Click(object sender, EventArgs e)
        {
            using (ProductoAplicarForms frm = new ProductoAplicarForms(modoSeleccion: true))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.Seleccionado != null)
                {
                    string dosis = SolicitarDosis(frm.Seleccionado.nombreProducto);
                    if (!string.IsNullOrWhiteSpace(dosis))
                        AgregarProductoAGrilla(frm.Seleccionado, dosis);
                }
            }
        }

        private string SolicitarDosis(string nombreProducto)
        {
            using (Form dialogo = new Form())
            using (Label etiqueta = new Label())
            using (TextBox entrada = new TextBox())
            using (Button aceptar = new Button())
            using (Button cancelar = new Button())
            {
                dialogo.Text = "Dosis propuesta";
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.MinimizeBox = false;
                dialogo.MaximizeBox = false;
                dialogo.ClientSize = new Size(380, 130);
                etiqueta.Text = "Dosis para " + nombreProducto + ":";
                etiqueta.SetBounds(12, 12, 350, 22);
                entrada.SetBounds(12, 40, 350, 24);
                aceptar.Text = "Aceptar";
                aceptar.DialogResult = DialogResult.OK;
                aceptar.SetBounds(190, 82, 80, 28);
                cancelar.Text = "Cancelar";
                cancelar.DialogResult = DialogResult.Cancel;
                cancelar.SetBounds(282, 82, 80, 28);
                dialogo.Controls.AddRange(new Control[] { etiqueta, entrada, aceptar, cancelar });
                dialogo.AcceptButton = aceptar;
                dialogo.CancelButton = cancelar;
                return dialogo.ShowDialog(this) == DialogResult.OK ? entrada.Text.Trim() : null;
            }
        }
    }
}
