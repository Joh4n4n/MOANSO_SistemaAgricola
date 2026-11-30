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
    public partial class frmSolicitudRecurso : Form
    {
        private class ItemRecursoCombo
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string TextoMostrar { get; set; }
        }
        public frmSolicitudRecurso()
        {
            InitializeComponent();
            Load += frmSolicitudRecurso_Load;
            cbtiporecursosolicitudprep.SelectedIndexChanged += cbtiporecursosolicitudprep_SelectedIndexChanged;
        }

        private void frmSolicitudRecurso_Load(object sender, EventArgs e)
        {
            dtpfechasolicitudprep.Value = DateTime.Now;
            ConfigurarGrilla();
            CargarCombos();
            LimpiarFormulario();
        }
        private void ConfigurarGrilla()
        {
            dgvrecursossolicitudprep.Columns.Clear();
            dgvrecursossolicitudprep.Columns.Add("tipo", "Tipo");
            dgvrecursossolicitudprep.Columns.Add("idRecurso", "ID");
            dgvrecursossolicitudprep.Columns.Add("codigo", "Código");
            dgvrecursossolicitudprep.Columns.Add("nombre", "Nombre");
            dgvrecursossolicitudprep.Columns.Add("cantidad", "Cantidad");

            dgvrecursossolicitudprep.Columns["idRecurso"].Visible = false;
            dgvrecursossolicitudprep.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvrecursossolicitudprep.AllowUserToAddRows = false;
            dgvrecursossolicitudprep.ReadOnly = true;
        }

        private void CargarCombos()
        {
            cbprioridadsolicitudprep.Items.Clear();
            cbprioridadsolicitudprep.Items.AddRange(new object[] { "Baja", "Media", "Alta" });
            cbprioridadsolicitudprep.SelectedIndex = 1;

            cbsolicitudestadoprep.Items.Clear();
            cbsolicitudestadoprep.Items.AddRange(new object[] { "Pendiente", "Aprobada", "Atendida" });
            cbsolicitudestadoprep.SelectedIndex = 0;

            cbtiporecursosolicitudprep.Items.Clear();
            cbtiporecursosolicitudprep.Items.AddRange(new object[] { "Maquinaria", "Herramienta" });
            cbtiporecursosolicitudprep.SelectedIndex = -1;

            cbrecursosolicitudprep.DataSource = null;
        }

        private void cbtiporecursosolicitudprep_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarRecursosPorTipo();
        }

        private void CargarRecursosPorTipo()
        {
            string tipo = cbtiporecursosolicitudprep.SelectedItem?.ToString() ?? string.Empty;
            List<ItemRecursoCombo> items = new List<ItemRecursoCombo>();

            if (tipo == "Maquinaria")
            {
                items = logMaquinaria.Instancia.ListarMaquinarias()
                    .Where(m => m.activo == "Activo")
                    .Select(m => new ItemRecursoCombo
                    {
                        Id = m.idMaquinaria,
                        Codigo = m.codigoMaquinaria,
                        Nombre = m.nombreMaquinaria,
                        TextoMostrar = $"{m.codigoMaquinaria} - {m.nombreMaquinaria}"
                    })
                    .ToList();
            }
            else if (tipo == "Herramienta")
            {
                items = logHerramienta.Instancia.ListarHerramientas()
                    .Where(h => h.activo == "Activo")
                    .Select(h => new ItemRecursoCombo
                    {
                        Id = h.idHerramienta,
                        Codigo = h.codigoHerramienta,
                        Nombre = h.nombreHerramienta,
                        TextoMostrar = $"{h.codigoHerramienta} - {h.nombreHerramienta} (Stock: {h.stockDisponible})"
                    })
                    .ToList();
            }

            cbrecursosolicitudprep.DataSource = null;
            if (items.Count > 0)
            {
                cbrecursosolicitudprep.DataSource = items;
                cbrecursosolicitudprep.DisplayMember = "TextoMostrar";
                cbrecursosolicitudprep.ValueMember = "Id";
                cbrecursosolicitudprep.SelectedIndex = -1;
            }
        }

        private void btnagregasoliprep_Click(object sender, EventArgs e)
        {
            if (cbtiporecursosolicitudprep.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el tipo de recurso (Maquinaria o Herramienta).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cbrecursosolicitudprep.SelectedItem is ItemRecursoCombo recursoSeleccionado))
            {
                MessageBox.Show("Seleccione un recurso de la lista.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtsolicitudcantidadprep.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida mayor a cero.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsolicitudcantidadprep.Focus();
                return;
            }

            string tipo = cbtiporecursosolicitudprep.SelectedItem.ToString();

            foreach (DataGridViewRow row in dgvrecursossolicitudprep.Rows)
            {
                if (row.Cells["tipo"].Value?.ToString() == tipo &&
                    Convert.ToInt32(row.Cells["idRecurso"].Value) == recursoSeleccionado.Id)
                {
                    int cantidadActual = Convert.ToInt32(row.Cells["cantidad"].Value);
                    row.Cells["cantidad"].Value = cantidadActual + cantidad;
                    txtsolicitudcantidadprep.Clear();
                    return;
                }
            }

            dgvrecursossolicitudprep.Rows.Add(
                tipo,
                recursoSeleccionado.Id,
                recursoSeleccionado.Codigo,
                recursoSeleccionado.Nombre,
                cantidad
            );

            txtsolicitudcantidadprep.Clear();
        }

        private void btnquitarrecursosoliprep_Click(object sender, EventArgs e)
        {
            if (dgvrecursossolicitudprep.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila de recursos solicitados para quitar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dgvrecursossolicitudprep.Rows.RemoveAt(dgvrecursossolicitudprep.SelectedRows[0].Index);
        }

        private void btnguardarsoliprep_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvrecursossolicitudprep.Rows.Count == 0)
                {
                    MessageBox.Show("Agregue al menos una herramienta o maquinaria a la solicitud.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SolicitudRecurso obj = new SolicitudRecurso
                {
                    codigoSolicitud = txCodigoSolicitudprep.Text.Trim(),
                    fechaSolicitud = dtpfechasolicitudprep.Value,
                    prioridad = cbprioridadsolicitudprep.SelectedItem?.ToString() ?? "Media",
                    estadoSolicitud = cbsolicitudestadoprep.SelectedItem?.ToString() ?? "Pendiente",
                    observaciones = txobservacionessolicitudprep.Text.Trim(),
                    activo = "Activo",
                    recursos = dgvrecursossolicitudprep.Rows.Cast<DataGridViewRow>().Select(row => new SolicitudRecursoDetalle
                    {
                        tipoRecurso = row.Cells["tipo"].Value?.ToString(),
                        idRecurso = Convert.ToInt32(row.Cells["idRecurso"].Value),
                        codigo = row.Cells["codigo"].Value?.ToString(),
                        nombre = row.Cells["nombre"].Value?.ToString(),
                        cantidad = Convert.ToInt32(row.Cells["cantidad"].Value)
                    }).ToList()
                };

                if (logSolicitudRecurso.Instancia.RegistrarSolicitud(obj, out string mensaje))
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la solicitud: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnlimpiarsoliprep_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txCodigoSolicitudprep.Clear();
            dtpfechasolicitudprep.Value = DateTime.Now;
            cbprioridadsolicitudprep.SelectedIndex = 1;
            cbsolicitudestadoprep.SelectedIndex = 0;
            txobservacionessolicitudprep.Clear();
            cbtiporecursosolicitudprep.SelectedIndex = -1;
            cbrecursosolicitudprep.DataSource = null;
            txtsolicitudcantidadprep.Clear();
            dgvrecursossolicitudprep.Rows.Clear();
        }

        private void btnmaquinariasoliprep_Click(object sender, EventArgs e)
        {
            using (frmMantenedorMaquinaria frm = new frmMantenedorMaquinaria())
            {
                frm.ShowDialog();
            }

            if (cbtiporecursosolicitudprep.SelectedItem?.ToString() == "Maquinaria")
                CargarRecursosPorTipo();
        }

        private void btnherramientasoliprep_Click(object sender, EventArgs e)
        {
            using (frmMantenedorHerramienta frm = new frmMantenedorHerramienta())
            {
                frm.ShowDialog();
            }

            if (cbtiporecursosolicitudprep.SelectedItem?.ToString() == "Herramienta")
                CargarRecursosPorTipo();
        }
    }
}
