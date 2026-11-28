using System;
using System.Linq;
using System.Windows.Forms;
using CapaEntidad.Sub_Trasplante_Entidad;
using CapaLogica.Sub_Trasplante_Logica;

namespace MOANSO_SistemaAgricola.Sub_TrasplanteFroms
{
    public partial class Pantalla2 : Form
    {
        // Trabajador seleccionado en la lista (null si no hay ninguno)
        private MantenerTrabajadores _seleccionado;

        public Pantalla2()
        {
            InitializeComponent();
        }

        // Al abrir la pantalla: llena los combos, configura la lista y carga los datos
        private void Pantalla2_Load(object sender, EventArgs e)
        {
            cboRol.Items.Clear();
            cboRol.Items.AddRange(new object[]
            {
                "Responsable de Campo",
                "Operador de Campo",
                "Operador de Maquinaria"
            });

            cboEstado.Items.Clear();
            cboEstado.Items.AddRange(new object[] { "Activo", "Inhabilitado" });

            ConfigurarLista();
            CargarLista();
        }

        // Los títulos ya existen como etiquetas en el diseño, por eso se oculta el encabezado
        private void ConfigurarLista()
        {
            lvTrabajadores.View = View.Details;
            lvTrabajadores.FullRowSelect = true;
            lvTrabajadores.MultiSelect = false;
            lvTrabajadores.HeaderStyle = ColumnHeaderStyle.None;
            lvTrabajadores.Columns.Clear();
            lvTrabajadores.Columns.Add("Nombre", 200);
            lvTrabajadores.Columns.Add("DNI", 100);
            lvTrabajadores.Columns.Add("Rol", 170);
            lvTrabajadores.Columns.Add("Estado", 100);
        }

        // Llena la lista con los trabajadores de la base de datos
        private void CargarLista()
        {
            try
            {
                lvTrabajadores.Items.Clear();
                _seleccionado = null;

                foreach (var t in MantenerTrabajadoresLogica.Instancia.ListarTrabajadores())
                {
                    var item = new ListViewItem(t.Apellidos + ", " + t.Nombres) { Tag = t };
                    item.SubItems.Add(t.DocumentoIdentidad);
                    item.SubItems.Add(t.Rol);
                    item.SubItems.Add(t.Estado ? "Activo" : "Inhabilitado");
                    lvTrabajadores.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar trabajadores: " + ex.Message);
            }
        }

        // Al elegir una fila, los datos pasan a los campos para poder editarlos
        private void lvTrabajadores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvTrabajadores.SelectedItems.Count == 0)
            {
                _seleccionado = null;
                return;
            }

            _seleccionado = (MantenerTrabajadores)lvTrabajadores.SelectedItems[0].Tag;

            textNombreYApellido.Text = _seleccionado.Apellidos + ", " + _seleccionado.Nombres;
            textBoxDNI.Text = _seleccionado.DocumentoIdentidad;
            cboRol.Text = _seleccionado.Rol;
            cboEstado.Text = _seleccionado.Estado ? "Activo" : "Inhabilitado";
        }

        // Toma los datos de los campos y crea el objeto para la capa lógica.
        // Devuelve null (y avisa) si el nombre no tiene el formato "Apellidos, Nombres".
        private MantenerTrabajadores LeerFormulario(int id, string codigoExistente)
        {
            string[] partes = textNombreYApellido.Text.Split(',');

            if (partes.Length != 2
                || string.IsNullOrWhiteSpace(partes[0])
                || string.IsNullOrWhiteSpace(partes[1]))
            {
                MessageBox.Show(
                    "Escriba el nombre con el formato: Apellidos, Nombres\n" +
                    "Ejemplo: Rojas Pérez, Marco",
                    "Validación");
                return null;
            }

            string dni = textBoxDNI.Text.Trim();

            return new MantenerTrabajadores
            {
                IdTrabajador = id,
                // Si es nuevo, el código se genera con el DNI; si ya existe, se conserva
                CodigoTrabajador = string.IsNullOrEmpty(codigoExistente)
                    ? "T" + dni
                    : codigoExistente,
                Apellidos = partes[0].Trim(),
                Nombres = partes[1].Trim(),
                DocumentoIdentidad = dni,
                Rol = cboRol.Text,
                Estado = cboEstado.Text == "Activo"
            };
        }

        private bool DniValido()
        {
            string dni = textBoxDNI.Text.Trim();
            return dni.Length == 8 && dni.All(char.IsDigit);
        }

        private void LimpiarCampos()
        {
            textNombreYApellido.Clear();
            textBoxDNI.Clear();
            cboRol.SelectedIndex = -1;
            cboEstado.SelectedIndex = -1;
            lvTrabajadores.SelectedItems.Clear();
            _seleccionado = null;
        }

        // Botón "Nuevo"
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!DniValido())
            {
                MessageBox.Show("El DNI debe tener 8 dígitos.", "Validación");
                return;
            }

            MantenerTrabajadores trabajador = LeerFormulario(0, null);
            if (trabajador == null)
                return;

            try
            {
                if (MantenerTrabajadoresLogica.Instancia.InsertarTrabajador(trabajador))
                {
                    MessageBox.Show("Trabajador registrado.");
                    LimpiarCampos();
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

        // Botón "Actualizar"
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                MessageBox.Show("Seleccione un trabajador de la lista.", "Validación");
                return;
            }

            if (!DniValido())
            {
                MessageBox.Show("El DNI debe tener 8 dígitos.", "Validación");
                return;
            }

            MantenerTrabajadores trabajador = LeerFormulario(
                _seleccionado.IdTrabajador, _seleccionado.CodigoTrabajador);
            if (trabajador == null)
                return;

            try
            {
                if (MantenerTrabajadoresLogica.Instancia.ActualizarTrabajador(trabajador))
                {
                    MessageBox.Show("Trabajador actualizado.");
                    LimpiarCampos();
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

        // Botón "Inhabilitar": no borra al trabajador, solo cambia su estado
        private void btnInhabilitar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                MessageBox.Show("Seleccione un trabajador de la lista.", "Validación");
                return;
            }

            if (MessageBox.Show("¿Inhabilitar a este trabajador?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (MantenerTrabajadoresLogica.Instancia.InhabilitarTrabajador(
                    _seleccionado.IdTrabajador))
                {
                    MessageBox.Show("Trabajador inhabilitado.");
                    LimpiarCampos();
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

        // ===== Botones de la barra superior =====

        // "Orden De Trasplante" -> Pantalla1
        private void btnOrden_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla1());
        }

        // "Trabajador" -> ya estamos aquí, solo refresca
        private void btnTrabajador_Click(object sender, EventArgs e)
        {
            CargarLista();
        }

        // "Registrar Trasplante" -> Pantalla3
        private void btnRegistrarTrasplante_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla3());
        }

        // "Registrar Incidencias" -> Pantalla4
        private void btnRegistrarIncidencias_Click(object sender, EventArgs e)
        {
            IrA(new Pantalla4());
        }

        // Abre la pantalla destino y oculta la actual
        private void IrA(Form destino)
        {
            destino.Show();
            this.Hide();
        }
    }
}