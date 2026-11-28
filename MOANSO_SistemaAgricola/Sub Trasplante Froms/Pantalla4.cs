using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla4 : Form
    {
        // Trasplante al que pertenecen las incidencias (null si se entró sin trasplante)
        private readonly RegistTrasplante _trasplante;

        // Constructor normal: lo usan los botones de Pantalla1 y Pantalla2
        public Pantalla4()
        {
            InitializeComponent();
        }

        // Constructor que recibe el trasplante desde Pantalla3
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
                MessageBox.Show("Para registrar una incidencia, primero registre el trasplante " +
                    "en la pantalla Registrar Trasplante.");
                return;
            }

            textBoxOrdenTraspla.Text = _trasplante.CodigoOrden;
            textBoxZonaTraspla.Text = _trasplante.ZonaTrasplante;
            CargarLista();
        }

        private void CargarTipos()
        {
            try
            {
                comboBoxTipoInciden.DataSource = RegistIncidenciaLogica.Instancia.ListarTiposIncidencia();
                comboBoxTipoInciden.DisplayMember = "Value";
                comboBoxTipoInciden.ValueMember = "Key";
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
                    .ListarIncidenciasPorTrasplante(_trasplante.IdTrasplante))
                {
                    ListViewItem item = new ListViewItem(
                        i.FechaRegistro.ToString("dd/MM/yyyy HH:mm"))
                    {
                        Tag = i
                    };
                    item.SubItems.Add(i.NombreTipoIncidencia);
                    item.SubItems.Add(i.ZonaTrasplante);
                    item.SubItems.Add(i.EstadoIncidencia);
                    RegistraIncidenc.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar incidencias: " + ex.Message);
            }
        }

        // Botón "Registrar"
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_trasplante == null)
            {
                MessageBox.Show("Primero registre el trasplante en la pantalla Registrar Trasplante.",
                    "Validación");
                return;
            }

            if (comboBoxTipoInciden.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el tipo de incidencia.", "Validación");
                return;
            }

            KeyValuePair<int, string> tipo =
                (KeyValuePair<int, string>)comboBoxTipoInciden.SelectedItem;

            RegistIncidencia incidencia = new RegistIncidencia
            {
                IdTrasplante = _trasplante.IdTrasplante,
                IdOperadorMaquinaria = _trasplante.IdOperadorMaquinaria,
                IdTipoIncidencia = tipo.Key,
                ZonaTrasplante = textBoxZonaTraspla.Text.Trim(),
                Descripcion = textBoxDescripcion.Text.Trim()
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

        // Botón "Enviar incidencia a Mantenimiento"
        private void btnEnviarMantenimiento_Click(object sender, EventArgs e)
        {
            if (RegistraIncidenc.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione una incidencia de la lista.", "Validación");
                return;
            }

            RegistIncidencia incidencia = (RegistIncidencia)RegistraIncidenc.SelectedItems[0].Tag;

            try
            {
                if (RegistIncidenciaLogica.Instancia.EnviarIncidenciaMantenimiento(
                    incidencia.IdIncidencia))
                {
                    MessageBox.Show("Incidencia enviada a mantenimiento.");
                }
                else
                {
                    MessageBox.Show("La incidencia ya fue enviada a mantenimiento.");
                }

                CargarLista();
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

        // ===== Botones de la barra superior =====

        private void btnOrden_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla1());
        }

        private void btnTrabajador_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla2());
        }

        // Al volver a Pantalla3 se le devuelve el trasplante para no perderlo
        private void btnRegistrarTrasplante_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla3(_trasplante));
        }

        private void btnRegistrarIncidencias_Click(object sender, EventArgs e)
        {
            CargarLista();
        }

        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }
    }
}