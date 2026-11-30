using CapaEntidad.SubPreparacionTrasplante;
using CapaLogica.log_subpreparaciontrasplante;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOANSO_SistemaAgricola.SubpreparaciontrasplanteForms
{
    public partial class frmMantenedorHerramienta : Form
    {
        private int _idHerramientaSeleccionada = 0;
        private List<Herramienta> _listaHerramientas = new List<Herramienta>();
        public frmMantenedorHerramienta()
        {
            InitializeComponent();
            Load += frmMantenedorHerramienta_Load;
        }

        private void frmMantenedorHerramienta_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarHerramientas();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            cbUnidadmediHerramienprep.Items.Clear();
            cbUnidadmediHerramienprep.Items.AddRange(new object[] { "Unidad", "Par", "Juego", "Caja" });
            cbUnidadmediHerramienprep.SelectedIndex = 0;

            cbDisponabilidadherramiprep.Items.Clear();
            cbDisponabilidadherramiprep.Items.AddRange(new object[] { "Disponible", "Agotada", "Mantenimiento" });
            cbDisponabilidadherramiprep.SelectedIndex = 0;

            cbestadoregistherramieprep.Items.Clear();
            cbestadoregistherramieprep.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cbestadoregistherramieprep.SelectedIndex = 0;
        }

        private void ListarHerramientas(string filtro = "")
        {
            _listaHerramientas = logHerramienta.Instancia.ListarHerramientas();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaHerramientas = _listaHerramientas
                    .Where(h => (h.codigoHerramienta ?? "").ToLower().Contains(f)
                              || (h.nombreHerramienta ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dgvHerramientaprep.DataSource = null;
            dgvHerramientaprep.DataSource = _listaHerramientas;
            dgvHerramientaprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHerramientaprep.ReadOnly = true;
            dgvHerramientaprep.AllowUserToAddRows = false;
        }

        private Herramienta ObtenerEntidadDesdeFormulario()
        {
            int.TryParse(txStockdispoherramiprep.Text.Trim(), out int stock);

            return new Herramienta
            {
                idHerramienta = _idHerramientaSeleccionada,
                codigoHerramienta = txCodigoHerramientaprep.Text.Trim(),
                nombreHerramienta = txNombreHerraprep.Text.Trim(),
                unidadMedida = cbUnidadmediHerramienprep.SelectedItem?.ToString() ?? cbUnidadmediHerramienprep.Text.Trim(),
                stockDisponible = stock,
                disponibilidad = cbDisponabilidadherramiprep.SelectedItem?.ToString() ?? cbDisponabilidadherramiprep.Text.Trim(),
                activo = cbestadoregistherramieprep.SelectedItem?.ToString() ?? "Activo"
            };
        }

        private void btnnuevoherramientaprep_Click(object sender, EventArgs e)
        {
            _idHerramientaSeleccionada = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logHerramienta.Instancia.InsertarHerramienta(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarHerramientas(txBuscarherramientaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btneditarherramientaprep_Click(object sender, EventArgs e)
        {
            if (_idHerramientaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una herramienta de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logHerramienta.Instancia.EditarHerramienta(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarHerramientas(txBuscarherramientaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitarherramientaprep_Click(object sender, EventArgs e)
        {
            if (_idHerramientaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una herramienta de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logHerramienta.Instancia.InhabilitarHerramienta(_idHerramientaSeleccionada, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarHerramientas(txBuscarherramientaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscarHerramientaprep_Click(object sender, EventArgs e)
        {
            ListarHerramientas(txBuscarherramientaprep.Text);
        }

        private void btnLimpiarherramientaprep_Click(object sender, EventArgs e)
        {
            txBuscarherramientaprep.Clear();
            ListarHerramientas();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idHerramientaSeleccionada = 0;
            txCodigoHerramientaprep.Clear();
            txNombreHerraprep.Clear();
            cbUnidadmediHerramienprep.SelectedIndex = 0;
            txStockdispoherramiprep.Clear();
            cbDisponabilidadherramiprep.SelectedIndex = 0;
            cbestadoregistherramieprep.SelectedIndex = 0;
        }

        private void dgvHerramientaprep_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dgvHerramientaprep.Rows[e.RowIndex].DataBoundItem as Herramienta;
            if (item == null) return;

            _idHerramientaSeleccionada = item.idHerramienta;
            txCodigoHerramientaprep.Text = item.codigoHerramienta;
            txNombreHerraprep.Text = item.nombreHerramienta;
            cbUnidadmediHerramienprep.Text = item.unidadMedida;
            txStockdispoherramiprep.Text = item.stockDisponible.ToString();
            cbDisponabilidadherramiprep.Text = item.disponibilidad;
            cbestadoregistherramieprep.Text = item.activo;
        }
    }
}
