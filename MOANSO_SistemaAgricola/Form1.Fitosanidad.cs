using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    public partial class Form1
    {
        // Menú nativo: conserva las posiciones y controles del formulario existente.
        private void InicializarMenuFitosanidad()
        {
            MenuItem fitosanidad = new MenuItem("Fitosanidad");
            MenuItem actor1 = new MenuItem("Trabajador de campo");
            actor1.MenuItems.Add(new MenuItem("Consulta de módulos", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmConsultaModulos())));
            actor1.MenuItems.Add(new MenuItem("Ficha y estado del módulo", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmFichaModulo())));
            actor1.MenuItems.Add(new MenuItem("Registro de estado y muestras", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmRegistroEstadoMuestras())));
            fitosanidad.MenuItems.Add(actor1);
            MenuItem actor4 = new MenuItem("Especialista Fitosanitario");
            actor4.MenuItems.Add(new MenuItem("Consulta del informe de desviación", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmConsultaInformeDesviacion())));
            actor4.MenuItems.Add(new MenuItem("Registro de inspección e incidencia", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmRegistroInspeccionIncidencia())));
            actor4.MenuItems.Add(new MenuItem("Mantenedor de tratamiento propuesto", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmMantenedorTratamiento())));
            actor4.MenuItems.Add(new MenuItem("Correcciones del tratamiento", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmCorreccionesTratamiento())));
            fitosanidad.MenuItems.Add(actor4);
            MenuItem actor8 = new MenuItem("Jefe de Fitosanidad");
            actor8.MenuItems.Add(new MenuItem("Tratamientos pendientes de revisión", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmTratamientosPendientes())));
            actor8.MenuItems.Add(new MenuItem("Revisión y decisión del tratamiento", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmRevisionTratamiento())));
            actor8.MenuItems.Add(new MenuItem("Solicitud de corrección", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmSolicitudCorreccion())));
            fitosanidad.MenuItems.Add(actor8);
            MenuItem actor11 = new MenuItem("Supervisor de Aplicación");
            actor11.MenuItems.Add(new MenuItem("Consulta de tratamientos aprobados", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmTratamientosAprobados())));
            actor11.MenuItems.Add(new MenuItem("Preparación de productos y equipos", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmPreparacionAplicacion())));
            actor11.MenuItems.Add(new MenuItem("Registro de la aplicación realizada", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmRegistroAplicacion())));
            actor11.MenuItems.Add(new MenuItem("Documento de tratamiento y aplicación", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmDocumentoAplicacion())));
            actor11.MenuItems.Add(new MenuItem("Seguimiento y evolución", (sender, e) => FitosanidadUi.AbrirPantalla(this, new FrmSeguimientoEvolucion())));
            fitosanidad.MenuItems.Add(actor11);
            this.Menu = new MainMenu(new[] { fitosanidad });
        }
    }
}
