using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla4 : Form
    {
        private readonly RegistTrasplante _trasplante;
        public Pantalla4()
        {
            InitializeComponent();
        }

        public Pantalla4(RegistTrasplante trasplante) : this()
        {
            _trasplante = trasplante;
        }

        private void Pantalla4_Load(object sender, EventArgs e)
        {
            CargarTipos();
            ConfigurarLista();

            if (_trasplante == null)
            {
                btnRegistrar.Enabled = false;
                btnEnviarMantenimiento.Enabled = false;
                MessageBox.Show("Para registrar una incidencia, primero registre el trasplante " +
                    "en la pantalla Registrar Trasplante.");
                return;
            }

            textBoxOrdenTraspla.Text = _trasplante.codigoTrasplante;
            textBoxZonaTraspla.Text = $"Módulo {_trasplante.idModulo}";
            CargarLista();
        }

        private void CargarTipos()
        {
            try
            {
                List<string> tipos = RegistIncidenciaLogica.Instancia.ListarTiposIncidencia();
                comboBoxTipoInciden.DataSource = null;
                comboBoxTipoInciden.DataSource = tipos;
                comboBoxTipoInciden.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de incidencia: " + ex.Message);
            }
        }

        // Columnas de la lista: Fecha, Tipo, Zona, Estado
        private void ConfigurarLista()
        {
            RegistraIncidenc.View = View.Details;
            RegistraIncidenc.FullRowSelect = true;
            RegistraIncidenc.MultiSelect = false;
            RegistraIncidenc.Columns.Clear();
            RegistraIncidenc.Columns.Add("Fecha", 130);
            RegistraIncidenc.Columns.Add("Tipo", 170);
            RegistraIncidenc.Columns.Add("Zona", 110);
            RegistraIncidenc.Columns.Add("Estado", 170);
        }

        // Muestra solo las incidencias del trasplante recibido
        private void CargarLista()
        {
            RegistraIncidenc.Items.Clear();

            if (_trasplante == null)
                return;

            try
            {
                foreach (RegistIncidencia i in RegistIncidenciaLogica.Instancia
                    .ListarIncidenciasPorTrasplante(_trasplante.idTrasplante))
                {
                    ListViewItem item = new ListViewItem(
                        i.fechaIncidencia.ToString("dd/MM/yyyy HH:mm"))
                    {
                        Tag = i
                    };
                    item.SubItems.Add(i.tipoIncidencia);
                    item.SubItems.Add(textBoxZonaTraspla.Text);
                    item.SubItems.Add(i.estado);
                    RegistraIncidenc.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar incidencias: " + ex.Message);
            }
        }

        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            if (_trasplante == null)
            {
                MessageBox.Show("Primero registre el trasplante en la pantalla Registrar Trasplante.",
                    "Validación");
                return;
            }

            string tipoIncidencia = comboBoxTipoInciden.SelectedItem?.ToString()
                ?? comboBoxTipoInciden.Text.Trim();

            if (string.IsNullOrWhiteSpace(tipoIncidencia))
            {
                MessageBox.Show("Seleccione o escriba el tipo de incidencia.", "Validación");
                return;
            }

            RegistIncidencia incidencia = new RegistIncidencia
            {
                idTrasplante = _trasplante.idTrasplante,
                idTrabajador = null,
                fechaIncidencia = DateTime.Now,
                tipoIncidencia = tipoIncidencia,
                descripcion = textBoxDescripcion.Text.Trim(),
                gravedad = "Media",
                estado = "Abierta",
                activo = "Activo"
            };

            try
            {
                if (RegistIncidenciaLogica.Instancia.InsertarIncidencia(incidencia))
                {
                    MessageBox.Show("Incidencia registrada.");
                    textBoxDescripcion.Clear();
                    comboBoxTipoInciden.SelectedIndex = -1;
                    CargarLista();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de base de datos: " + ex.Message);
            }
        }

        private void btnEnviarMantenimiento_Click_1(object sender, EventArgs e)
        {
            if (RegistraIncidenc.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione una incidencia de la lista para enviar a mantenimiento.",
                    "Validación");
                return;
            }

            if (!(RegistraIncidenc.SelectedItems[0].Tag is RegistIncidencia seleccionada))
                return;

            try
            {
                if (RegistIncidenciaLogica.Instancia.EnviarIncidenciaMantenimiento(
                    seleccionada.idIncidencia))
                {
                    MessageBox.Show("Incidencia enviada a mantenimiento.");
                    CargarLista();
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el estado de la incidencia.");
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de base de datos: " + ex.Message);
            }
        }

        private void btnOrden4_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla1());
        }

        private void btnTrabajador4_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla2());
        }

        private void btnTrasplante4_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla3(_trasplante));
        }

        private void btnIncidencias4_Click(object sender, EventArgs e)
        {
            CargarLista();
        }
    }
}