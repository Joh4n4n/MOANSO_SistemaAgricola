using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla1 : Form
    {
        // IDs temporales mientras no tengas login (cámbialos por ids reales de tu BD)
        private const int IdResponsableCampo = 1;

        // Clase auxiliar para mostrar texto y guardar el id en la misma lista
        private class Item
        {
            public int Id { get; set; }
            public string Texto { get; set; } = "";
            public override string ToString() => Texto;
        }

        public Pantalla1()
        {
            InitializeComponent();
        }

        // Se ejecuta al abrir la pantalla
        private void Pantalla1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        // Carga las tres listas. Se usa al abrir y al pulsar el botón de refrescar.
        private void CargarDatos()
        {
            try
            {
                CargarOrdenes();
                CargarTrabajadores();
                CargarMaquinas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void CargarOrdenes()
        {
            var ordenes = RegistrodeAsignacionLogica.Instancia.ListarOrdenesTrasplante()
                .Select(o => new Item { Id = o.Key, Texto = o.Value })
                .ToList();

            cboOrden.DataSource = ordenes;
            cboOrden.DisplayMember = "Texto";
            cboOrden.ValueMember = "Id";
            cboOrden.SelectedIndex = -1;
        }

        private void CargarTrabajadores()
        {
            clbTrabajadores.Items.Clear();

            foreach (var t in RegistrodeAsignacionLogica.Instancia.ListarTrabajadoresDisponibles())
            {
                clbTrabajadores.Items.Add(new Item
                {
                    Id = t.IdTrabajador,
                    Texto = $"{t.Apellidos}, {t.Nombres} — {t.Rol}"
                });
            }
        }

        private void CargarMaquinas()
        {
            // Si tu lista de máquinas se llama distinto, cambia checkedListBox2 aquí
            clbMaquinas.Items.Clear();

            foreach (var m in RegistrodeAsignacionLogica.Instancia.ListarMaquinasDisponibles())
            {
                clbMaquinas.Items.Add(new Item { Id = m.Key, Texto = m.Value });
            }
        }

        // Botón "Orden de Trasplante": como ya estás en esta pantalla, solo refresca los datos
        private void buttonOrdeTras_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        // Al elegir una orden, la zona se llena sola
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Item orden = cboOrden.SelectedItem as Item;

            if (orden == null)
            {
                BoxZona1.Text = "";
                return;
            }

            BoxZona1.Text = RegistrodeAsignacionLogica.Instancia
                .ObtenerZonaOrden(orden.Id);
        }

        // Evento opcional: muestra cuántos trabajadores llevas marcados
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // No es obligatorio. Puedes dejarlo vacío.
        }

        private void buttonRegistrar_Click(object sender, EventArgs e)
        {
            Item orden = cboOrden.SelectedItem as Item;

            if (orden == null)
            {
                MessageBox.Show("Seleccione una orden de trasplante.", "Validación");
                return;
            }

            var trabajadores = clbTrabajadores.CheckedItems.Cast<Item>().ToList();
            var maquinas = clbMaquinas.CheckedItems.Cast<Item>().ToList();

            var asignacion = new RegistrodeAsignacion
            {
                IdOrdenTrasplante = orden.Id,
                IdResponsableCampo = IdResponsableCampo,
                IdTrabajadores = trabajadores.Select(t => t.Id).ToList(),
                IdMaquinas = maquinas.Select(m => m.Id).ToList(),
                EstadoAsignacion = "Registrada"
            };

            try
            {
                if (RegistrodeAsignacionLogica.Instancia.RegistrarAsignacion(asignacion))
                {
                    MessageBox.Show("Asignación registrada y notificada a los operadores.");
                    LimpiarSeleccion();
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

        private void LimpiarSeleccion()
        {
            for (int i = 0; i < clbTrabajadores.Items.Count; i++)
                clbTrabajadores.SetItemChecked(i, false);

            for (int i = 0; i < clbMaquinas.Items.Count; i++)
                clbMaquinas.SetItemChecked(i, false);
        }
    }
}