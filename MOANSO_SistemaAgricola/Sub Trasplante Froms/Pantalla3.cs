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
            CargarTrasplanteEnCurso();
        }

        private void CargarTrasplanteEnCurso()
        {
            try
            {
                if (_trasplanteEnCurso == null)
                {
                    _trasplanteEnCurso = RegistTrasplanteLogica.Instancia
                        .ListarTrasplantes()
                        .FirstOrDefault(t => !string.Equals(
                            t.estado, "Finalizado", StringComparison.OrdinalIgnoreCase));
                }

                if (_trasplanteEnCurso != null)
                {
                    textBoxOrden.Text = _trasplanteEnCurso.codigoTrasplante;
                    textBoxZona1.Text = $"Módulo {_trasplanteEnCurso.idModulo}";
                    textBoxCantaplanTrans.Text = _trasplanteEnCurso.cantidadPlantas.ToString();
                    textBoxObservacion.Text = _trasplanteEnCurso.observaciones;
                    Calendario.Value = _trasplanteEnCurso.fechaTrasplante == default(DateTime)
                        ? DateTime.Now
                        : _trasplanteEnCurso.fechaTrasplante;

                    btnAvance.Enabled = true;
                    btnFinalizar.Enabled = true;
                }
                else
                {
                    LimpiarCampos();
                    btnAvance.Enabled = true;
                    btnFinalizar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el trasplante: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            textBoxOrden.Clear();
            textBoxZona1.Clear();
            textBoxMaqui.Clear();
            textBoxOperad.Clear();
            textBoxCantaplanTrans.Clear();
            textBoxObservacion.Clear();
            Calendario.Value = DateTime.Now;
        }


        // ===== Botones de la barra superior =====

        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }

        private void btnOrden3_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla1());
        }

        private void btnTrabajador3_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla2());
        }

        private void btnTrasplante3_Click(object sender, EventArgs e)
        {
            _trasplanteEnCurso = null;
            CargarTrasplanteEnCurso();
        }

        private void btnIncidencias3_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla4(_trasplanteEnCurso));
        }

        private void btnAvance_Click(object sender, EventArgs e)
        {
            string codigo = textBoxOrden.Text.Trim();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingrese el código de la orden o trasplante.", "Validación");
                return;
            }

            string soloDigitosModulo = new string(textBoxZona1.Text.Where(char.IsDigit).ToArray());
            if (!int.TryParse(soloDigitosModulo, out int idModulo) || idModulo <= 0)
            {
                MessageBox.Show("Ingrese el número de módulo en Zona (ejemplo: 1 o Módulo 1).", "Validación");
                return;
            }

            if (!int.TryParse(textBoxCantaplanTrans.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad de plantas válida.", "Validación");
                return;
            }

            RegistTrasplante trasplante = new RegistTrasplante
            {
                idTrasplante = _trasplanteEnCurso?.idTrasplante ?? 0,
                codigoTrasplante = codigo,
                idModulo = idModulo,
                fechaTrasplante = Calendario.Value,
                cantidadPlantas = cantidad,
                observaciones = textBoxObservacion.Text.Trim(),
                estado = "En ejecución",
                activo = "Activo"
            };

            try
            {
                bool guardado = trasplante.idTrasplante > 0
                    ? RegistTrasplanteLogica.Instancia.ActualizarTrasplante(trasplante)
                    : RegistTrasplanteLogica.Instancia.InsertarTrasplante(trasplante);

                if (guardado)
                {
                    _trasplanteEnCurso = trasplante;
                    MessageBox.Show(trasplante.idTrasplante > 0
                        ? "Avance actualizado correctamente."
                        : "Avance guardado. Estado: En ejecución.");

                    btnAvance.Enabled = true;
                    btnFinalizar.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el avance del trasplante.");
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

        private void btnFinalizar_Click_1(object sender, EventArgs e)
        {
            if(_trasplanteEnCurso == null)
            {
                MessageBox.Show("No hay un trasplante en ejecución.");
                return;
            }

            if (MessageBox.Show("¿Confirmar finalización del trasplante?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string codigo = textBoxOrden.Text.Trim();
            string soloDigitosModulo = new string(textBoxZona1.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingrese el código de la orden o trasplante.", "Validación");
                return;
            }
            if (!int.TryParse(soloDigitosModulo, out int idModulo) || idModulo <= 0)
            {
                MessageBox.Show("Ingrese un número de módulo válido.", "Validación");
                return;
            }
            if (!int.TryParse(textBoxCantaplanTrans.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad de plantas válida.", "Validación");
                return;
            }

            _trasplanteEnCurso.codigoTrasplante = codigo;
            _trasplanteEnCurso.idModulo = idModulo;
            _trasplanteEnCurso.fechaTrasplante = Calendario.Value;
            _trasplanteEnCurso.cantidadPlantas = cantidad;
            _trasplanteEnCurso.observaciones = textBoxObservacion.Text.Trim();
            _trasplanteEnCurso.estado = "Finalizado";

            try
            {
                if (RegistTrasplanteLogica.Instancia.ActualizarTrasplante(_trasplanteEnCurso))
                {
                    MessageBox.Show("Trasplante finalizado.");
                    _trasplanteEnCurso = null;
                    LimpiarCampos();
                    CargarTrasplanteEnCurso();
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
    }
}
