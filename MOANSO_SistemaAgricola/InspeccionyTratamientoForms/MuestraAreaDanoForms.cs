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
    public partial class MuestraAreaDanoForms : Form
    {
        private int _idMuestraSeleccionada = 0;
        private List<MuestraAreaDano> _listaMuestras = new List<MuestraAreaDano>();
        public MuestraAreaDanoForms()
        {
            InitializeComponent();
            Load += MuestraAreaDanoForms_Load;
        }

        private void MuestraAreaDanoForms_Load(object sender, EventArgs e)
        {
            ListarMuestras();
            LimpiarCampos();
        }
        private void ListarMuestras(string filtro = "")
        {
            _listaMuestras = logMuestraAreaDano.Instancia.ListarMuestras();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaMuestras = _listaMuestras
                    .Where(m => (m.codigoMuestra ?? "").ToLower().Contains(f)
                              || m.idTratamiento.ToString().Contains(f))
                    .ToList();
            }

            dtgvMuestrasRegistInspc.DataSource = null;
            dtgvMuestrasRegistInspc.DataSource = _listaMuestras;
            dtgvMuestrasRegistInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgvMuestrasRegistInspc.ReadOnly = true;
            dtgvMuestrasRegistInspc.AllowUserToAddRows = false;
        }

        private MuestraAreaDano ObtenerEntidadDesdeFormulario()
        {
            int.TryParse(txTratamientoMuestraDetaInspc.Text.Trim(), out int idTratamiento);

            return new MuestraAreaDano
            {
                idMuestra = _idMuestraSeleccionada,
                idTratamiento = idTratamiento,
                codigoMuestra = txCodigoMuestraDetaInspc.Text.Trim(),
                fechaToma = dtpFechaMuestraDetaInspec.Value,
                areaAfectada = txAreaDetaMuestraInspc.Text.Trim(),
                descripcionMuestra = txDescripcionMuestraDetaInspc.Text.Trim(),
                activo = "Activo"
            };
        }

        private void btnNuevoMuestraInspec_Click(object sender, EventArgs e)
        {
            _idMuestraSeleccionada = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logMuestraAreaDano.Instancia.InsertarMuestra(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMuestras(txBuscarCodigoMuestraInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarMuestraInspec_Click(object sender, EventArgs e)
        {
            if (_idMuestraSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una muestra de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logMuestraAreaDano.Instancia.EditarMuestra(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMuestras(txBuscarCodigoMuestraInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitarMuestraInspec_Click(object sender, EventArgs e)
        {
            if (_idMuestraSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una muestra de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logMuestraAreaDano.Instancia.InhabilitarMuestra(_idMuestraSeleccionada, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarMuestras(txBuscarCodigoMuestraInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscarCodigoMuestraInspc_Click(object sender, EventArgs e)
        {
            ListarMuestras(txBuscarCodigoMuestraInspc.Text);
        }

        private void btnLimpiarMuestraInspc_Click(object sender, EventArgs e)
        {
            txBuscarCodigoMuestraInspc.Clear();
            ListarMuestras();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            _idMuestraSeleccionada = 0;
            txCodigoMuestraDetaInspc.Clear();
            txTratamientoMuestraDetaInspc.Clear();
            dtpFechaMuestraDetaInspec.Value = DateTime.Now;
            txAreaDetaMuestraInspc.Clear();
            txDescripcionMuestraDetaInspc.Clear();
        }

        private void dtgvMuestrasRegistInspc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dtgvMuestrasRegistInspc.Rows[e.RowIndex].DataBoundItem as MuestraAreaDano;
            if (item == null) return;

            _idMuestraSeleccionada = item.idMuestra;
            txCodigoMuestraDetaInspc.Text = item.codigoMuestra;
            txTratamientoMuestraDetaInspc.Text = item.idTratamiento.ToString();
            dtpFechaMuestraDetaInspec.Value = item.fechaToma;
            txAreaDetaMuestraInspc.Text = item.areaAfectada;
            txDescripcionMuestraDetaInspc.Text = item.descripcionMuestra;
        }
    }
}
