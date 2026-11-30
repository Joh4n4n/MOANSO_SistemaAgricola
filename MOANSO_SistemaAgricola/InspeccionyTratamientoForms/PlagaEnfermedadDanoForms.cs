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
    public partial class PlagaEnfermedadDanoForms : Form
    {
        private int _idPlagaSeleccionada = 0;
        private readonly bool _modoSeleccion;
        public PlagaEnfermedadDano Seleccionada { get; private set; }
        private List<PlagaEnfermedadDano> _listaPlagas = new List<PlagaEnfermedadDano>();
        public PlagaEnfermedadDanoForms(bool modoSeleccion = false)
        {
            InitializeComponent();
            _modoSeleccion = modoSeleccion;
            Load += PlagaEnfermedadDanoForms_Load;
            dtgvCatalogoPlagaInspc.CellDoubleClick += dtgvCatalogoPlagaInspc_CellDoubleClick;
        }
        private void PlagaEnfermedadDanoForms_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarPlagas();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            cbCategoriaplagaDetaInspc.Items.Clear();
            cbCategoriaplagaDetaInspc.Items.AddRange(new object[] { "Plaga", "Enfermedad", "Daño" });
            cbCategoriaplagaDetaInspc.SelectedIndex = -1;

            cbSeveridadPlagaDetaInspc.Items.Clear();
            cbSeveridadPlagaDetaInspc.Items.AddRange(new object[] { "Baja", "Media", "Alta" });
            cbSeveridadPlagaDetaInspc.SelectedIndex = -1;
        }

        private void ListarPlagas(string filtro = "")
        {
            _listaPlagas = logPlagaEnfermedadDano.Instancia.ListarPlagas();
            if (_modoSeleccion)
                _listaPlagas = _listaPlagas.Where(p => string.Equals(p.activo, "Activo", StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaPlagas = _listaPlagas
                    .Where(p => (p.codigo ?? "").ToLower().Contains(f)
                              || (p.nombre ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dtgvCatalogoPlagaInspc.DataSource = null;
            dtgvCatalogoPlagaInspc.DataSource = _listaPlagas;
            dtgvCatalogoPlagaInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgvCatalogoPlagaInspc.ReadOnly = true;
            dtgvCatalogoPlagaInspc.AllowUserToAddRows = false;
        }

        private PlagaEnfermedadDano ObtenerEntidadDesdeFormulario()
        {
            return new PlagaEnfermedadDano
            {
                idPlagaEnfermedad = _idPlagaSeleccionada,
                codigo = txCodigoPlagaInspc.Text.Trim(),
                nombre = txNombrePlagaDetaInspc.Text.Trim(),
                categoria = cbCategoriaplagaDetaInspc.SelectedItem?.ToString() ?? cbCategoriaplagaDetaInspc.Text.Trim(),
                severidad = cbSeveridadPlagaDetaInspc.SelectedItem?.ToString() ?? cbSeveridadPlagaDetaInspc.Text.Trim(),
                activo = "Activo"
            };
        }

        private void btnBuscarPlagaInspc_Click(object sender, EventArgs e)
        {
            ListarPlagas(txBuscarCodigoPlagaInspc.Text);
        }

        private void btnNuevoPlagaInspc_Click(object sender, EventArgs e)
        {
            _idPlagaSeleccionada = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logPlagaEnfermedadDano.Instancia.InsertarPlaga(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarPlagas(txBuscarCodigoPlagaInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarPlagaInspc_Click(object sender, EventArgs e)
        {
            if (_idPlagaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione un registro de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logPlagaEnfermedadDano.Instancia.EditarPlaga(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarPlagas(txBuscarCodigoPlagaInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitarPlagaInspc_Click(object sender, EventArgs e)
        {
            if (_idPlagaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione un registro de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logPlagaEnfermedadDano.Instancia.InhabilitarPlaga(_idPlagaSeleccionada, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarPlagas(txBuscarCodigoPlagaInspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiarpLagaInspc_Click(object sender, EventArgs e)
        {
            txBuscarCodigoPlagaInspc.Clear();
            ListarPlagas();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idPlagaSeleccionada = 0;
            txCodigoPlagaInspc.Clear();
            txNombrePlagaDetaInspc.Clear();
            cbCategoriaplagaDetaInspc.SelectedIndex = -1;
            cbSeveridadPlagaDetaInspc.SelectedIndex = -1;
            txDescripcionPlagaDetaInspc.Clear();
        }

        private void dtgvCatalogoPlagaInspc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dtgvCatalogoPlagaInspc.Rows[e.RowIndex].DataBoundItem as PlagaEnfermedadDano;
            if (item == null) return;

            _idPlagaSeleccionada = item.idPlagaEnfermedad;
            txCodigoPlagaInspc.Text = item.codigo;
            txNombrePlagaDetaInspc.Text = item.nombre;
            cbCategoriaplagaDetaInspc.Text = item.categoria;
            cbSeveridadPlagaDetaInspc.Text = item.severidad;
        }

        private void dtgvCatalogoPlagaInspc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_modoSeleccion || e.RowIndex < 0) return;
            Seleccionada = dtgvCatalogoPlagaInspc.Rows[e.RowIndex].DataBoundItem as PlagaEnfermedadDano;
            if (Seleccionada != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
