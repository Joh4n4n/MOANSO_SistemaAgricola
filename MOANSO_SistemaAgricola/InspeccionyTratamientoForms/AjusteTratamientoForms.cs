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
    public partial class AjusteTratamientoForms : Form
    {
        private int _idAjusteSeleccionado = 0;
        private List<AjusteTratamiento> _listaAjustes = new List<AjusteTratamiento>();
        public AjusteTratamientoForms()
        {
            InitializeComponent();
            Load += AjusteTratamientoForms_Load;
        }

        private void AjusteTratamientoForms_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarAjustes();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            cbMotivoAjusteDetaInspc.Items.Clear();
            cbMotivoAjusteDetaInspc.Items.AddRange(new object[]
            {
                "Cambio de producto por stock",
                "Ajuste de dosis por severidad",
                "Condiciones climáticas",
                "Corrección técnica"
            });
            cbMotivoAjusteDetaInspc.SelectedIndex = -1;
        }

        private void ListarAjustes(string filtro = "")
        {
            _listaAjustes = logAjusteTratamiento.Instancia.ListarAjustes();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaAjustes = _listaAjustes
                    .Where(a => a.idAjuste.ToString().Contains(f)
                              || a.idTratamiento.ToString().Contains(f)
                              || (a.motivoAjuste ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dtgvAjustesRegistradosInspc.DataSource = null;
            dtgvAjustesRegistradosInspc.DataSource = _listaAjustes;
            dtgvAjustesRegistradosInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgvAjustesRegistradosInspc.ReadOnly = true;
            dtgvAjustesRegistradosInspc.AllowUserToAddRows = false;
        }

        private AjusteTratamiento ObtenerEntidadDesdeFormulario()
        {
            int.TryParse(txTrataAsociAjusteDetaInspc.Text.Trim(), out int idTratamiento);

            return new AjusteTratamiento
            {
                idAjuste = _idAjusteSeleccionado,
                idTratamiento = idTratamiento,
                fechaAjuste = dtpFechaAjusteDetaInspc.Value,
                motivoAjuste = cbMotivoAjusteDetaInspc.SelectedItem?.ToString() ?? cbMotivoAjusteDetaInspc.Text.Trim(),
                detalleAjuste = txDetalleDetaAjusteInspc.Text.Trim(),
                activo = "Activo"
            };
        }

        private void btnNuevoAjusteInspc_Click(object sender, EventArgs e)
        {
            _idAjusteSeleccionado = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logAjusteTratamiento.Instancia.InsertarAjuste(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarAjustes(txBuscarCodigoAjusteInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarAjusteInspc_Click(object sender, EventArgs e)
        {
            if (_idAjusteSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un ajuste de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logAjusteTratamiento.Instancia.EditarAjuste(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarAjustes(txBuscarCodigoAjusteInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabiliatrAjusteInspc_Click(object sender, EventArgs e)
        {
            if (_idAjusteSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un ajuste de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logAjusteTratamiento.Instancia.InhabilitarAjuste(_idAjusteSeleccionado, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarAjustes(txBuscarCodigoAjusteInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscarAjusteInspc_Click(object sender, EventArgs e)
        {
            ListarAjustes(txBuscarCodigoAjusteInspc.Text);
        }

        private void btnLimpiarAjusteInspc_Click(object sender, EventArgs e)
        {
            txBuscarCodigoAjusteInspc.Clear();
            ListarAjustes();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            _idAjusteSeleccionado = 0;
            txCodigoDetaAjusteInspc.Clear();
            txTrataAsociAjusteDetaInspc.Clear();
            dtpFechaAjusteDetaInspc.Value = DateTime.Now;
            cbMotivoAjusteDetaInspc.SelectedIndex = -1;
            txDetalleDetaAjusteInspc.Clear();
        }

        private void dtgvAjustesRegistradosInspc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dtgvAjustesRegistradosInspc.Rows[e.RowIndex].DataBoundItem as AjusteTratamiento;
            if (item == null) return;

            _idAjusteSeleccionado = item.idAjuste;
            txTrataAsociAjusteDetaInspc.Text = item.idTratamiento.ToString();
            dtpFechaAjusteDetaInspc.Value = item.fechaAjuste;
            cbMotivoAjusteDetaInspc.Text = item.motivoAjuste;
            txDetalleDetaAjusteInspc.Text = item.detalleAjuste;
        }
    }
}
