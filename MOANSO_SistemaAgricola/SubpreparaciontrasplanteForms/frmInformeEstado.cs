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
    public partial class frmInformeEstado : Form
    {
        private class ItemModuloTurnoCombo
        {
            public int Id { get; set; }
            public string TextoMostrar { get; set; }
        }

        private List<InformeEstado> _listaInformes = new List<InformeEstado>();
        public frmInformeEstado()
        {
            InitializeComponent();
            ConfigurarEstadosInforme();
            Load += frmInformeEstado_Load;
        }

        private void ConfigurarEstadosInforme()
        {
            cbestadoinformeprep.Items.Clear();
            cbestadoinformeprep.Items.AddRange(new object[] { "Registrado", "Observado", "Apto" });
            cbestadoinformeprep.SelectedIndex = cbestadoinformeprep.Items.Count > 0 ? 0 : -1;
        }

        private void frmInformeEstado_Load(object sender, EventArgs e)
        {
            dtpfechainformeprep.Value = DateTime.Now;
            CargarCombos();
            ListarInformes();
            LimpiarFormulario();
        }

        private void CargarCombos()
        {
            try
            {
                var modulosTurno = logModuloTurnoCampo.Instancia.ListarModulosTurno()
                    .Where(m => m.activo == "Activo")
                    .Select(m => new ItemModuloTurnoCombo
                    {
                        Id = m.idModuloTurno,
                        TextoMostrar = $"Mód {m.idModulo} - {m.turno} ({m.fechaTurno:dd/MM/yyyy}) [{m.estadoModulo}]"
                    })
                    .ToList();

                cbModeloturnoinformeprep.DataSource = null;
                cbModeloturnoinformeprep.DataSource = modulosTurno;
                cbModeloturnoinformeprep.DisplayMember = "TextoMostrar";
                cbModeloturnoinformeprep.ValueMember = "Id";
                cbModeloturnoinformeprep.SelectedIndex = modulosTurno.Count > 0 ? 0 : -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar módulos/turnos: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListarInformes()
        {
            try
            {
                _listaInformes = logInformeEstado.Instancia.ListarInformes()
                    .Where(i => i.activo == "Activo")
                    .ToList();

                dtgvinformeestadoregistradoprep.DataSource = null;
                dtgvinformeestadoregistradoprep.DataSource = _listaInformes;
                dtgvinformeestadoregistradoprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dtgvinformeestadoregistradoprep.ReadOnly = true;
                dtgvinformeestadoregistradoprep.AllowUserToAddRows = false;

                if (dtgvinformeestadoregistradoprep.Columns.Contains("activo"))
                    dtgvinformeestadoregistradoprep.Columns["activo"].Visible = false;
                if (dtgvinformeestadoregistradoprep.Columns.Contains("idInformeEstado"))
                    dtgvinformeestadoregistradoprep.Columns["idInformeEstado"].HeaderText = "ID";
                if (dtgvinformeestadoregistradoprep.Columns.Contains("idModuloTurno"))
                    dtgvinformeestadoregistradoprep.Columns["idModuloTurno"].HeaderText = "Módulo / Turno";
                if (dtgvinformeestadoregistradoprep.Columns.Contains("fechaInforme"))
                    dtgvinformeestadoregistradoprep.Columns["fechaInforme"].HeaderText = "Fecha";
                if (dtgvinformeestadoregistradoprep.Columns.Contains("condicionCampo"))
                    dtgvinformeestadoregistradoprep.Columns["condicionCampo"].HeaderText = "Condición";
                if (dtgvinformeestadoregistradoprep.Columns.Contains("estadoInforme"))
                    dtgvinformeestadoregistradoprep.Columns["estadoInforme"].HeaderText = "Estado";
                if (dtgvinformeestadoregistradoprep.Columns.Contains("observaciones"))
                    dtgvinformeestadoregistradoprep.Columns["observaciones"].HeaderText = "Observaciones";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar informes de estado: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarInformeprep_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbModeloturnoinformeprep.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un módulo y turno.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbModeloturnoinformeprep.Focus();
                    return;
                }

                InformeEstado obj = new InformeEstado
                {
                    idModuloTurno = Convert.ToInt32(cbModeloturnoinformeprep.SelectedValue),
                    idUsuario = "SISTEMA",
                    fechaInforme = dtpfechainformeprep.Value,
                    condicionCampo = txcondicioninformeprep.Text.Trim(),
                    observaciones = txObservacionesadiinformeprep.Text.Trim(),
                    estadoInforme = cbestadoinformeprep.SelectedItem?.ToString() ?? "Registrado",
                    activo = "Activo"
                };

                if (logInformeEstado.Instancia.RegistrarInforme(obj, out string mensaje))
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    ListarInformes();
                }
                else
                {
                    MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el informe de estado: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarInformeprep_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cbModeloturnoinformeprep.SelectedIndex = cbModeloturnoinformeprep.Items.Count > 0 ? 0 : -1;
            dtpfechainformeprep.Value = DateTime.Now;
            cbestadoinformeprep.SelectedIndex = cbestadoinformeprep.Items.Count > 0 ? 0 : -1;
            txcondicioninformeprep.Clear();
            txObservacionesadiinformeprep.Clear();
        }

        private void btnmoduloinformeprep_Click(object sender, EventArgs e)
        {
            using (frmMantenedorModuloTurno frm = new frmMantenedorModuloTurno())
            {
                frm.ShowDialog();
            }

            CargarCombos();
        }
    }
}
