using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla1 : Form
    {
        private bool _cargandoDatos;
        private bool _actualizandoOrdenes;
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
        private async void Pantalla1_Load(object sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            if (_cargandoDatos)
                return;

            _cargandoDatos = true;
            UseWaitCursor = true;
            try
            {
                Task<List<KeyValuePair<int, string>>> ordenesTask = Task.Run(
                    () => RegistrodeAsignacionLogica.Instancia.ListarOrdenesTrasplante());
                Task<List<MantenerTrabajadores>> trabajadoresTask = Task.Run(
                    () => RegistrodeAsignacionLogica.Instancia.ListarTrabajadoresDisponibles());
                Task<List<KeyValuePair<int, string>>> maquinasTask = Task.Run(
                    () => RegistrodeAsignacionLogica.Instancia.ListarMaquinasDisponibles());

                await Task.WhenAll(ordenesTask, trabajadoresTask, maquinasTask);
                if (IsDisposed)
                    return;

                CargarOrdenes(ordenesTask.Result);
                CargarTrabajadores(trabajadoresTask.Result);
                CargarMaquinas(maquinasTask.Result);
            }
            catch (Exception ex)
            {
                if (IsDisposed)
                    return;

                Exception causa = ex.GetBaseException();
                MessageBox.Show(
                    "No se pudieron cargar los datos de Supabase. La pantalla sigue disponible; compruebe la conexión e intente actualizar.\n\n" + causa.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _cargandoDatos = false;
                if (!IsDisposed)
                    UseWaitCursor = false;
            }
        }

        private void CargarOrdenes(List<KeyValuePair<int, string>> ordenes)
        {
            var items = ordenes
                .Select(o => new Item { Id = o.Key, Texto = o.Value })
                .ToList();

            _actualizandoOrdenes = true;
            try
            {
                cboOrden.DataSource = items;
                cboOrden.DisplayMember = "Texto";
                cboOrden.ValueMember = "Id";
                cboOrden.SelectedIndex = -1;
            }
            finally
            {
                _actualizandoOrdenes = false;
            }
        }
        private void CargarTrabajadores(List<MantenerTrabajadores> trabajadores)
        {
            clbTrabajadores.Items.Clear();
            foreach (var t in trabajadores)
            {
                clbTrabajadores.Items.Add(new Item
                {
                    Id = t.idTrabajador,
                    Texto = $"{t.nombreCompleto} — {t.cargo}"
                });
            }
        }

        private void CargarMaquinas(List<KeyValuePair<int, string>> maquinas)
        {
            clbMaquinas.Items.Clear();
            foreach (var m in maquinas)
                clbMaquinas.Items.Add(new Item { Id = m.Key, Texto = m.Value });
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

        private async void cboOrden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_actualizandoOrdenes)
                return;

            Item orden = cboOrden.SelectedItem as Item;
            if (orden == null)
            {
                BoxZona1.Text = "";
                return;
            }

            int idSeleccionado = orden.Id;
            BoxZona1.Text = "Consultando módulo…";
            try
            {
                string zona = await Task.Run(() => RegistrodeAsignacionLogica.Instancia.ObtenerZonaOrden(idSeleccionado));
                Item actual = cboOrden.SelectedItem as Item;
                if (!IsDisposed && actual != null && actual.Id == idSeleccionado)
                    BoxZona1.Text = zona;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    BoxZona1.Text = "No disponible";
                    MessageBox.Show("No se pudo consultar el módulo en Supabase. La interfaz sigue respondiendo.\n\n" + ex.GetBaseException().Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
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

        private async void buttonOrdeTras1_Click(object sender, EventArgs e)
        {
            await CargarDatosAsync();
        }
    }
}
