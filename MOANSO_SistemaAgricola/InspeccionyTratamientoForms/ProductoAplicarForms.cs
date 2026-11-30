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
    public partial class ProductoAplicarForms : Form
    {
        private int _idProductoSeleccionado = 0;
        private readonly bool _modoSeleccion;
        public ProductoAplicar Seleccionado { get; private set; }
        private List<ProductoAplicar> _listaProductos = new List<ProductoAplicar>();
        public ProductoAplicarForms(bool modoSeleccion = false)
        {
            InitializeComponent();
            _modoSeleccion = modoSeleccion;
            Load += ProductoAplicarForms_Load;
            dtgvProductRegistrInspc.CellDoubleClick += dtgvProductRegistrInspc_CellDoubleClick;
        }

        private void ProductoAplicarForms_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarProductos();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            cbUnidadMediProInspc.Items.Clear();
            cbUnidadMediProInspc.Items.AddRange(new object[] { "L", "mL", "kg", "g", "L/Ha", "kg/Ha" });
            cbUnidadMediProInspc.SelectedIndex = -1;

            cbEstadoProInspc.Items.Clear();
            cbEstadoProInspc.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cbEstadoProInspc.SelectedIndex = 0;
        }

        private void ListarProductos(string filtro = "")
        {
            _listaProductos = logProductoAplicar.Instancia.ListarProductos();
            if (_modoSeleccion)
                _listaProductos = _listaProductos.Where(p => string.Equals(p.activo, "Activo", StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                _listaProductos = _listaProductos
                    .Where(p => (p.codigoProducto ?? "").ToLower().Contains(f)
                              || (p.nombreProducto ?? "").ToLower().Contains(f))
                    .ToList();
            }

            dtgvProductRegistrInspc.DataSource = null;
            dtgvProductRegistrInspc.DataSource = _listaProductos;
            dtgvProductRegistrInspc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgvProductRegistrInspc.ReadOnly = true;
            dtgvProductRegistrInspc.AllowUserToAddRows = false;
        }

        private ProductoAplicar ObtenerEntidadDesdeFormulario()
        {
            decimal.TryParse(txStockDispoProInspc.Text.Trim(), out decimal stock);

            return new ProductoAplicar
            {
                idProducto = _idProductoSeleccionado,
                codigoProducto = txCodigoProductoInspc.Text.Trim(),
                nombreProducto = txNombreProductoInspc.Text.Trim(),
                principioActivo = txPrincipioActiProInspec.Text.Trim(),
                unidadMedida = cbUnidadMediProInspc.SelectedItem?.ToString() ?? cbUnidadMediProInspc.Text.Trim(),
                stockDisponible = stock,
                activo = cbEstadoProInspc.SelectedItem?.ToString() ?? "Activo"
            };
        }

        private void btnBuscarProductosCodigoInspc_Click(object sender, EventArgs e)
        {
            ListarProductos(txBuscarCodigoProinspc.Text);
        }

        private void btnNuevoProInspc_Click(object sender, EventArgs e)
        {
            _idProductoSeleccionado = 0;
            var obj = ObtenerEntidadDesdeFormulario();

            if (logProductoAplicar.Instancia.InsertarProducto(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarProductos(txBuscarCodigoProinspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarNuevoProInspc_Click(object sender, EventArgs e)
        {
            if (_idProductoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = ObtenerEntidadDesdeFormulario();

            if (logProductoAplicar.Instancia.EditarProducto(obj, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarProductos(txBuscarCodigoProinspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInhabilitarProducInspc_Click(object sender, EventArgs e)
        {
            if (_idProductoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla para inhabilitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logProductoAplicar.Instancia.InhabilitarProducto(_idProductoSeleccionado, out string mensaje))
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarProductos(txBuscarCodigoProinspc.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiarProductoInspc_Click(object sender, EventArgs e)
        {
            txBuscarCodigoProinspc.Clear();
            ListarProductos();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _idProductoSeleccionado = 0;
            txCodigoProductoInspc.Clear();
            txNombreProductoInspc.Clear();
            txPrincipioActiProInspec.Clear();
            cbUnidadMediProInspc.SelectedIndex = -1;
            txStockDispoProInspc.Clear();
            cbEstadoProInspc.SelectedIndex = 0;
        }

        private void dtgvProductRegistrInspc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dtgvProductRegistrInspc.Rows[e.RowIndex].DataBoundItem as ProductoAplicar;
            if (item == null) return;

            _idProductoSeleccionado = item.idProducto;
            txCodigoProductoInspc.Text = item.codigoProducto;
            txNombreProductoInspc.Text = item.nombreProducto;
            txPrincipioActiProInspec.Text = item.principioActivo;
            cbUnidadMediProInspc.Text = item.unidadMedida;
            txStockDispoProInspc.Text = item.stockDisponible.ToString();
            cbEstadoProInspc.Text = item.activo;
        }

        private void dtgvProductRegistrInspc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_modoSeleccion || e.RowIndex < 0) return;
            Seleccionado = dtgvProductRegistrInspc.Rows[e.RowIndex].DataBoundItem as ProductoAplicar;
            if (Seleccionado != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
