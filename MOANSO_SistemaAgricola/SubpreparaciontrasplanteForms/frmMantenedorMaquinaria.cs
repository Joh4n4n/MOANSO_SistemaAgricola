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
    public partial class frmMantenedorMaquinaria : Form
    {
        private int _idMaquinariaSeleccionada = 0;
        private List<Maquinaria> _listaMaquinarias = new List<Maquinaria>();
        public frmMantenedorMaquinaria()
        {
            InitializeComponent();
            Load += frmMantenedorMaquinaria_Load;
        }

        private void frmMantenedorMaquinaria_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarMaquinarias();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            cbdisponabilidadmaquiprep.Items.Clear();
            cbdisponabilidadmaquiprep.Items.AddRange(new object[] { "Disponible", "En uso", "Mantenimiento" });
            cbdisponabilidadmaquiprep.SelectedIndex = 0;

            cbestadomaquinprep.Items.Clear();
            cbestadomaquinprep.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cbestadomaquinprep.SelectedIndex = 0;
        }

        private void ListarMaquinarias(string filtro = "")
        {
            _listaMaquinarias = logMaquinaria.Instancia.ListarMaquinarias();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaMaquinarias = _listaMaquinarias
                    .Where(m => (m.codigoMaquinaria ?? "").ToLower().Contains(f)
                              || (m.nombreMaquinaria ?? "").ToLower().Contains(f)
                              || (m.tipoMaquinaria ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dgvmaquinariaprep.DataSource = null;
            dgvmaquinariaprep.DataSource = _listaMaquinarias;
            dgvmaquinariaprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvmaquinariaprep.ReadOnly = true;
            dgvmaquinariaprep.AllowUserToAddRows = false;
        }

        private Maquinaria ObtenerEntidadDesdeFormulario()
        {
            return new Maquinaria
            {
                idMaquinaria = _idMaquinariaSeleccionada,
                codigoMaquinaria = txtCodigomaquinariaprep.Text.Trim(),
                nombreMaquinaria = txtnombremaquinariaprep.Text.Trim(),
                tipoMaquinaria = txtipomaquinariaprep.Text.Trim(),
                disponibilidad = cbdisponabilidadmaquiprep.SelectedItem?.ToString() ?? cbdisponabilidadmaquiprep.Text.Trim(),
                activo = cbestadomaquinprep.SelectedItem?.ToString() ?? "Activo"
            };
        }

        private void btnNuevaMaquinariaprep_Click(object sender, EventArgs e)
        {
            _idMaquinariaSeleccionada = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logMaquinaria.Instancia.InsertarMaquinaria(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMaquinarias(txBuscarmaquinariaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarmaquinariaprep_Click(object sender, EventArgs e)
        {
            if (_idMaquinariaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una maquinaria de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logMaquinaria.Instancia.EditarMaquinaria(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMaquinarias(txBuscarmaquinariaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitarmaquinariaprep_Click(object sender, EventArgs e)
        {
            if (_idMaquinariaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una maquinaria de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logMaquinaria.Instancia.InhabilitarMaquinaria(_idMaquinariaSeleccionada, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMaquinarias(txBuscarmaquinariaprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiarMaquinariaprep_Click(object sender, EventArgs e)
        {
            txBuscarmaquinariaprep.Clear();
            ListarMaquinarias();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idMaquinariaSeleccionada = 0;
            txtCodigomaquinariaprep.Clear();
            txtnombremaquinariaprep.Clear();
            txtipomaquinariaprep.Clear();
            cbdisponabilidadmaquiprep.SelectedIndex = 0;
            cbestadomaquinprep.SelectedIndex = 0;
        }

        private void btnBuscarMaquinariaprep_Click(object sender, EventArgs e)
        {
            ListarMaquinarias(txBuscarmaquinariaprep.Text);
        }

        private void dgvmaquinariaprep_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dgvmaquinariaprep.Rows[e.RowIndex].DataBoundItem as Maquinaria;
            if (item == null) return;

            _idMaquinariaSeleccionada = item.idMaquinaria;
            txtCodigomaquinariaprep.Text = item.codigoMaquinaria;
            txtnombremaquinariaprep.Text = item.nombreMaquinaria;
            txtipomaquinariaprep.Text = item.tipoMaquinaria;
            cbdisponabilidadmaquiprep.Text = item.disponibilidad;
            cbestadomaquinprep.Text = item.activo;
        }
    }
}
