using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla3 : Form
    {
        // Asignación pendiente que se muestra en pantalla (null si no hay)
        private RegistTrasplante _asignacionActual;

        // Trasplante ya guardado y aún no finalizado (null si no hay)
        private RegistTrasplante _trasplanteEnCurso;

        // Constructor normal (lo usa el diseñador y los botones de otras pantallas)
        public Pantalla3()
        {
            InitializeComponent();
        }

        // Constructor para volver desde Pantalla4 sin perder el trasplante en curso
        public Pantalla3(RegistTrasplante trasplanteEnCurso) : this()
        {
            _trasplanteEnCurso = trasplanteEnCurso;
        }

        private void Pantalla3_Load(object sender, EventArgs e)
        {
            Calendario.Value = DateTime.Now;
            CargarAsignacion();
        }

        // Toma el primer Operador de Maquinaria activo de la base de datos
        private int ObtenerIdOperador()
        {
            MantenerTrabajadores operador = MantenerTrabajadoresLogica.Instancia
                .ListarTrabajadoresActivos()
                .FirstOrDefault(t => string.Equals(
                    t.Rol, "Operador de Maquinaria",
                    StringComparison.OrdinalIgnoreCase));

            return operador == null ? 0 : operador.IdTrabajador;
        }

        // Muestra el trasplante en curso o la siguiente asignación pendiente
        private void CargarAsignacion()
        {
            // Caso 1: hay un trasplante guardado que aún no se finaliza
            if (_trasplanteEnCurso != null)
            {
                textBoxOrden.Text = _trasplanteEnCurso.CodigoOrden;
                textBoxZona1.Text = _trasplanteEnCurso.ZonaTrasplante;
                textBoxMaqui.Text = _trasplanteEnCurso.MaquinasAsignadas;
                textBoxOperad.Text = _trasplanteEnCurso.NombreOperador;

                btnAvance.Enabled = false;
                btnFinalizar.Enabled = true;
                return;
            }

            // Caso 2: se busca la asignación pendiente del operador
            try
            {
                int idOperador = ObtenerIdOperador();

                if (idOperador == 0)
                {
                    MessageBox.Show("No hay operadores de maquinaria activos registrados.");
                    return;
                }

                List<RegistTrasplante> pendientes = RegistTrasplanteLogica.Instancia
                    .ListarAsignacionesPendientes(idOperador);

                if (pendientes.Count == 0)
                {
                    _asignacionActual = null;
                    LimpiarCampos();
                    btnAvance.Enabled = false;
                    btnFinalizar.Enabled = false;
                    MessageBox.Show("No hay asignaciones pendientes para este operador.");
                    return;
                }

                // La lista viene de la más reciente a la más antigua: se toma la más antigua
                _asignacionActual = pendientes.Last();

                textBoxOrden.Text = _asignacionActual.CodigoOrden;
                textBoxZona1.Text = _asignacionActual.ZonaTrasplante;
                textBoxMaqui.Text = _asignacionActual.MaquinasAsignadas;
                textBoxOperad.Text = _asignacionActual.NombreOperador;

                btnAvance.Enabled = true;
                btnFinalizar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la asignación: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            textBoxOrden.Clear();
            textBoxZona1.Clear();
            textBoxMaqui.Clear();
            textBoxOperad.Clear();
        }

        // Botón "Guardar Avance"
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_asignacionActual == null)
            {
                MessageBox.Show("No hay una asignación para registrar.", "Validación");
                return;
            }

            int cantidad;
            if (!int.TryParse(textBoxCantaplanTrans.Text.Trim(), out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad de plantas válida.", "Validación");
                return;
            }

            RegistTrasplante trasplante = new RegistTrasplante
            {
                IdAsignacion = _asignacionActual.IdAsignacion,
                IdOperadorMaquinaria = _asignacionActual.IdOperadorMaquinaria,
                FechaEjecucion = Calendario.Value,
                CantidadPlantasTrasplantadas = cantidad,
                Observaciones = textBoxObservacion.Text.Trim(),
                EstadoTrasplante = "En ejecución"
            };

            try
            {
                if (RegistTrasplanteLogica.Instancia.InsertarTrasplante(trasplante))
                {
                    // Se completan los datos de la asignación en el mismo objeto
                    trasplante.IdOrdenTrasplante = _asignacionActual.IdOrdenTrasplante;
                    trasplante.CodigoOrden = _asignacionActual.CodigoOrden;
                    trasplante.ZonaTrasplante = _asignacionActual.ZonaTrasplante;
                    trasplante.MaquinasAsignadas = _asignacionActual.MaquinasAsignadas;
                    trasplante.NombreOperador = _asignacionActual.NombreOperador;

                    _trasplanteEnCurso = trasplante;

                    MessageBox.Show("Trasplante registrado. Estado: En ejecución.");

                    btnAvance.Enabled = false;
                    btnFinalizar.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se registró el trasplante. La asignación ya tiene " +
                        "un trasplante o el operador no está autorizado.");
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

        // Botón "Confirmar Finalizacion"
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (_trasplanteEnCurso == null)
            {
                MessageBox.Show("No hay un trasplante en ejecución.");
                return;
            }

            if (MessageBox.Show("¿Confirmar finalización del trasplante?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (RegistTrasplanteLogica.Instancia.RegistrarFinalizacion(
                    _trasplanteEnCurso.IdTrasplante))
                {
                    MessageBox.Show("Trasplante finalizado.");

                    _trasplanteEnCurso = null;

                    textBoxCantaplanTrans.Clear();
                    textBoxObservacion.Clear();
                    Calendario.Value = DateTime.Now;

                    CargarAsignacion();
                }
                else
                {
                    MessageBox.Show("No se pudo finalizar el trasplante.");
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

        // ===== Botones de la barra superior =====

        private void btnOrden_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla1());
        }

        private void btnTrabajador_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla2());
        }

        private void btnRegistrarTrasplante_Click(object sender, EventArgs e)
        {
            CargarAsignacion();
        }

        // Aquí se entrega el trasplante en curso a Pantalla4
        private void btnRegistrarIncidencias_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla4(_trasplanteEnCurso));
        }

        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }
    }
}