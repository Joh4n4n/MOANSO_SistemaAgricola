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
    public partial class frmOrdenTrasplante : Form
    {

        private class ItemComboReferencia
        {
            public int Id { get; set; }
            public string TextoMostrar { get; set; }
        }

        private List<OrdenTrasplante> _listaOrdenes = new List<OrdenTrasplante>();
        public frmOrdenTrasplante()
        {
            InitializeComponent();
            Load += frmOrdenTrasplante_Load;
        }

        private void frmOrdenTrasplante_Load(object sender, EventArgs e)
        {
            dtpfechaemisionprep.Value = DateTime.Now;
            CargarCombos();
            ListarOrdenes();
            LimpiarFormulario();
        }

        private void CargarCombos()
        {
            try
            {
                // 1. Solicitudes de recursos activas
                var solicitudes = logSolicitudRecurso.Instancia.ListarSolicitudes()
                    .Where(s => s.activo == "Activo")
                    .Select(s => new ItemComboReferencia
                    {
                        Id = s.idSolicitud,
                        TextoMostrar = $"{s.codigoSolicitud} - {s.estadoSolicitud} ({s.prioridad})"
                    })
                    .ToList();

                cbsolicitudreferenciaprep.DataSource = null;
                cbsolicitudreferenciaprep.DataSource = solicitudes;
                cbsolicitudreferenciaprep.DisplayMember = "TextoMostrar";
                cbsolicitudreferenciaprep.ValueMember = "Id";
                cbsolicitudreferenciaprep.SelectedIndex = -1;

                // 2. Informes de estado activos
                var informes = logInformeEstado.Instancia.ListarInformes()
                    .Where(i => i.activo == "Activo")
                    .Select(i => new ItemComboReferencia
                    {
                        Id = i.idInformeEstado,
                        TextoMostrar = $"INF-{i.idInformeEstado} | Mód/Turno {i.idModuloTurno} ({i.estadoInforme})"
                    })
                    .ToList();

                cbinformeestadoreferenciaprep.DataSource = null;
                cbinformeestadoreferenciaprep.DataSource = informes;
                cbinformeestadoreferenciaprep.DisplayMember = "TextoMostrar";
                cbinformeestadoreferenciaprep.ValueMember = "Id";
                cbinformeestadoreferenciaprep.SelectedIndex = -1;

                // 3. Estados de la orden
                cbestadoordenprep.Items.Clear();
                cbestadoordenprep.Items.AddRange(new object[] { "Emitida", "En Proceso", "Completada" });
                cbestadoordenprep.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar referencias: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListarOrdenes()
        {
            try
            {
                _listaOrdenes = logOrdenTrasplante.Instancia.ListarOrdenes()
                    .Where(o => o.activo == "Activo")
                    .ToList();

                dtgvordenestrasplprep.DataSource = null;
                dtgvordenestrasplprep.DataSource = _listaOrdenes;
                dtgvordenestrasplprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dtgvordenestrasplprep.ReadOnly = true;
                dtgvordenestrasplprep.AllowUserToAddRows = false;

                if (dtgvordenestrasplprep.Columns.Contains("idOrdenTrasplante"))
                    dtgvordenestrasplprep.Columns["idOrdenTrasplante"].Visible = false;
                if (dtgvordenestrasplprep.Columns.Contains("activo"))
                    dtgvordenestrasplprep.Columns["activo"].Visible = false;
                if (dtgvordenestrasplprep.Columns.Contains("codigoOrden"))
                    dtgvordenestrasplprep.Columns["codigoOrden"].HeaderText = "Código Orden";
                if (dtgvordenestrasplprep.Columns.Contains("idSolicitud"))
                    dtgvordenestrasplprep.Columns["idSolicitud"].HeaderText = "Solicitud";
                if (dtgvordenestrasplprep.Columns.Contains("idInformeEstado"))
                    dtgvordenestrasplprep.Columns["idInformeEstado"].HeaderText = "Informe Estado";
                if (dtgvordenestrasplprep.Columns.Contains("fechaEmision"))
                    dtgvordenestrasplprep.Columns["fechaEmision"].HeaderText = "Fecha";
                if (dtgvordenestrasplprep.Columns.Contains("estadoOrden"))
                    dtgvordenestrasplprep.Columns["estadoOrden"].HeaderText = "Estado";
                if (dtgvordenestrasplprep.Columns.Contains("observaciones"))
                    dtgvordenestrasplprep.Columns["observaciones"].HeaderText = "Observaciones";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar órdenes de trasplante: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnemitirordenprep_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbsolicitudreferenciaprep.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione una solicitud de referencia.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbsolicitudreferenciaprep.Focus();
                    return;
                }

                if (cbinformeestadoreferenciaprep.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un informe de estado de referencia.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbinformeestadoreferenciaprep.Focus();
                    return;
                }

                OrdenTrasplante obj = new OrdenTrasplante
                {
                    codigoOrden = txCodigoordenprep.Text.Trim(),
                    idSolicitud = Convert.ToInt32(cbsolicitudreferenciaprep.SelectedValue),
                    idInformeEstado = Convert.ToInt32(cbinformeestadoreferenciaprep.SelectedValue),
                    fechaEmision = dtpfechaemisionprep.Value,
                    estadoOrden = cbestadoordenprep.SelectedItem?.ToString() ?? "Emitida",
                    observaciones = txOvservacionesprep.Text.Trim(),
                    activo = "Activo"
                };

                if (logOrdenTrasplante.Instancia.RegistrarOrden(obj, out string mensaje))
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    ListarOrdenes();
                }
                else
                {
                    MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al emitir la orden de trasplante: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnlimpiarordenprep_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txCodigoordenprep.Clear();
            cbsolicitudreferenciaprep.SelectedIndex = -1;
            cbinformeestadoreferenciaprep.SelectedIndex = -1;
            dtpfechaemisionprep.Value = DateTime.Now;
            cbestadoordenprep.SelectedIndex = 0;
            txOvservacionesprep.Clear();
        }
    }
}
