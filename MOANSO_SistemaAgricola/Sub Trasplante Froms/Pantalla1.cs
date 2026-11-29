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
                    Id = t.idTrabajador,
                    Texto = $"{t.nombreCompleto} — {t.cargo}"
                });
            }
        }

        private void CargarMaquinas()
        {
            clbMaquinas.Items.Clear();

            foreach (var m in RegistrodeAsignacionLogica.Instancia.ListarMaquinasDisponibles())
            {
                clbMaquinas.Items.Add(new Item { Id = m.Key, Texto = m.Value });
            }
        }


        // Evento opcional: muestra cuántos trabajadores llevas marcados
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // No es obligatorio. Puedes dejarlo vacío.
        }

        private void LimpiarSeleccion()
        {
            for (int i = 0; i < clbTrabajadores.Items.Count; i++)
                clbTrabajadores.SetItemChecked(i, false);

            for (int i = 0; i < clbMaquinas.Items.Count; i++)
                clbMaquinas.SetItemChecked(i, false);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Item orden = cboOrden.SelectedItem as Item;

            if (orden == null)
            {
                MessageBox.Show("Seleccione una orden de trasplante.", "Validación");
                return;
            }

            var trabajadores = clbTrabajadores.CheckedItems.Cast<Item>().ToList();
            var maquinas = clbMaquinas.CheckedItems.Cast<Item>().ToList();

            var idsTrabajadores = trabajadores.Select(t => t.Id).ToList();
            var idsMaquinas = maquinas.Select(m => m.Id).ToList();

            var asignacion = new RegistrodeAsignacion
            {
                idTrasplante = orden.Id,
                fechaAsignacion = DateTime.Now,
                estado = "Asignado",
                activo = "Activo"
            };

            try
            {
                if (RegistrodeAsignacionLogica.Instancia.RegistrarAsignacion(
                    asignacion, idsTrabajadores, idsMaquinas))
                {
                    MessageBox.Show("Asignación registrada correctamente.");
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

        private void cboOrden_SelectedIndexChanged(object sender, EventArgs e)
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

        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }

        private void btnIncidencias1_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla4());
        }

        private void btnTrasplante1_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla3());
        }

        private void btnTrabajador1_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla2());
        }

        private void buttonOrdeTras1_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}