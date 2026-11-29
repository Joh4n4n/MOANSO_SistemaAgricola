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
    public partial class frmMantenedorModuloTurno : Form
    {
        private class ItemModuloCampo
        {
            public int IdModulo { get; set; }
            public string Texto { get; set; }
        }

        private int _idModuloTurnoSeleccionado = 0;
        private List<ModuloTurnoCampo> _listaModulosTurno = new List<ModuloTurnoCampo>();
        public frmMantenedorModuloTurno()
        {
            InitializeComponent();
        }

        private void frmMantenedorModuloTurno_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarModulosTurno();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            // Módulos base del campo (ajusta si los cargas desde otra capa lógica)
            var modulos = new List<ItemModuloCampo>
            {
                new ItemModuloCampo { IdModulo = 1, Texto = "Módulo 01" },
                new ItemModuloCampo { IdModulo = 2, Texto = "Módulo 02" },
                new ItemModuloCampo { IdModulo = 3, Texto = "Módulo 03" },
                new ItemModuloCampo { IdModulo = 4, Texto = "Módulo 04" }
            };

            cbModuloturnoprep.DataSource = null;
            cbModuloturnoprep.DataSource = modulos;
            cbModuloturnoprep.DisplayMember = "Texto";
            cbModuloturnoprep.ValueMember = "IdModulo";
            cbModuloturnoprep.SelectedIndex = -1;

            cbTurnoModuloturnoprep.Items.Clear();
            cbTurnoModuloturnoprep.Items.AddRange(new object[] { "Mañana", "Tarde", "Noche" });
            cbTurnoModuloturnoprep.SelectedIndex = 0;

            cbestadomoduloprep.Items.Clear();
            cbestadomoduloprep.Items.AddRange(new object[] { "Disponible", "En preparación", "Ocupado", "Inhabilitado" });
            cbestadomoduloprep.SelectedIndex = 0;

            cbestadoregistromoduloprep.Items.Clear();
            cbestadoregistromoduloprep.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cbestadoregistromoduloprep.SelectedIndex = 0;
        }

        private void ListarModulosTurno(string filtro = "")
        {
            _listaModulosTurno = logModuloTurnoCampo.Instancia.ListarModulosTurno();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaModulosTurno = _listaModulosTurno
                    .Where(m => m.idModulo.ToString().Contains(f)
                              || (m.turno ?? "").ToLower().Contains(f)
                              || (m.estadoModulo ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dgvModuloTurnoprep.DataSource = null;
            dgvModuloTurnoprep.DataSource = _listaModulosTurno;
            dgvModuloTurnoprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModuloTurnoprep.ReadOnly = true;
            dgvModuloTurnoprep.AllowUserToAddRows = false;
        }

        private ModuloTurnoCampo ObtenerEntidadDesdeFormulario()
        {
            int idModulo = cbModuloturnoprep.SelectedValue != null
                ? Convert.ToInt32(cbModuloturnoprep.SelectedValue)
                : 0;

            return new ModuloTurnoCampo
            {
                idModuloTurno = _idModuloTurnoSeleccionado,
                idModulo = idModulo,
                turno = cbTurnoModuloturnoprep.SelectedItem?.ToString() ?? cbTurnoModuloturnoprep.Text.Trim(),
                fechaTurno = dtpfechaturnoprep.Value,
                estadoModulo = cbestadomoduloprep.SelectedItem?.ToString() ?? cbestadomoduloprep.Text.Trim(),
                activo = cbestadoregistromoduloprep.SelectedItem?.ToString() ?? "Activo"
            };
        }

        private void btnNuevomodulotrunoprep_Click(object sender, EventArgs e)
        {
            _idModuloTurnoSeleccionado = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logModuloTurnoCampo.Instancia.InsertarModuloTurno(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarModulosTurno(txModuloTurnoprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarModulotiempoprep_Click(object sender, EventArgs e)
        {
            if (_idModuloTurnoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un registro de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logModuloTurnoCampo.Instancia.EditarModuloTurno(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarModulosTurno(txModuloTurnoprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_inhabilitarmoduloturnoprep_Click(object sender, EventArgs e)
        {
            if (_idModuloTurnoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un registro de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logModuloTurnoCampo.Instancia.InhabilitarModuloTurno(_idModuloTurnoSeleccionado, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarModulosTurno(txModuloTurnoprep.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscarporModuloprep_Click(object sender, EventArgs e)
        {
            ListarModulosTurno(txModuloTurnoprep.Text);
        }

        private void btnLimpiarModuloprep_Click(object sender, EventArgs e)
        {
            txModuloTurnoprep.Clear();
            ListarModulosTurno();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idModuloTurnoSeleccionado = 0;
            cbModuloturnoprep.SelectedIndex = -1;
            cbTurnoModuloturnoprep.SelectedIndex = 0;
            dtpfechaturnoprep.Value = DateTime.Now;
            cbestadomoduloprep.SelectedIndex = 0;
            cbestadoregistromoduloprep.SelectedIndex = 0;
        }

        private void dgvModuloTurnoprep_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dgvModuloTurnoprep.Rows[e.RowIndex].DataBoundItem as ModuloTurnoCampo;
            if (item == null) return;

            _idModuloTurnoSeleccionado = item.idModuloTurno;
            cbModuloturnoprep.SelectedValue = item.idModulo;
            cbTurnoModuloturnoprep.Text = item.turno;
            dtpfechaturnoprep.Value = item.fechaTurno;
            cbestadomoduloprep.Text = item.estadoModulo;
            cbestadoregistromoduloprep.Text = item.activo;
        }
    }
}
