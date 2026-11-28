using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogica.log_Sub_Seguimiento;
using CapaEntidad;

namespace MOANSO_SistemaAgricola.Sub_SeguimientoForms
{
    public partial class SeguiProgramacion : Form
    {
        public SeguiProgramacion()
        {
            InitializeComponent();
        }

        private void SeguiProgramacion_Load(object sender, EventArgs e)
        {
            CargarModulos();
            CargarSupervisores();
            ListarProgramaciones();
            LimpiarCampos();
        }
        private void CargarModulos()
        {
            try
            {
                List<Modulo> listaModulos = logModuloSeguimiento.Instancia.ListarModulos();

                cbModuloPro.DataSource = null;
                cbModuloPro.DisplayMember = "NombreModulo";
                cbModuloPro.ValueMember = "idModulo";
                cbModuloPro.DataSource = listaModulos;
                cbModuloPro.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los módulos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSupervisores()
        {
            cbSupervisorPro.Items.Clear();
            cbSupervisorPro.Items.Add("Juan Pérez");
            cbSupervisorPro.Items.Add("María García");
            cbSupervisorPro.Items.Add("Carlos López");
            cbSupervisorPro.SelectedIndex = -1;
        }

        private void ListarProgramaciones()
        {
            try
            {
                dtgvProgramacionRegis.DataSource = null;
                dtgvProgramacionRegis.DataSource = logProgramacionSeguimiento.Instancia.ListarProgramacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar las programaciones: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnLimpiarPro_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            dtpFechaEvaluacionPro.Value = DateTime.Today;
            cbModuloPro.SelectedIndex = -1;
            cbSupervisorPro.SelectedIndex = -1;
            cbModuloPro.Focus();
        }

        private void btnGuardarPro_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                EntProgramacionSemanal prog = new EntProgramacionSemanal
                {
                    fechaevaluacion = dtpFechaEvaluacionPro.Value.Date,
                    IdModulo = Convert.ToInt32(cbModuloPro.SelectedValue),
                    estado = "Programado"
                };

                logProgramacionSeguimiento.Instancia.InsertarProgramacion(prog);

                MessageBox.Show("Programación registrada correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ListarProgramaciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la programación: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            if (cbModuloPro.SelectedIndex == -1 || cbModuloPro.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un módulo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbModuloPro.Focus();
                return false;
            }

            if (cbSupervisorPro.SelectedIndex == -1 && string.IsNullOrWhiteSpace(cbSupervisorPro.Text))
            {
                MessageBox.Show("Selecciona un supervisor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbSupervisorPro.Focus();
                return false;
            }

            return true;
        }

        private void btnMantenedorModulo_Click(object sender, EventArgs e)
        {
            using (SeguiModuloMantenedor frm = new SeguiModuloMantenedor())
            {
                frm.ShowDialog();
            }

            CargarModulos();
        }
    }
}
