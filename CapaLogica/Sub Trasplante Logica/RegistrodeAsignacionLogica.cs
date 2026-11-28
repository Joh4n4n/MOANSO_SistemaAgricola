using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class RegistrodeAsignacionLogica
    {
        private static readonly RegistrodeAsignacionLogica _instancia =
            new RegistrodeAsignacionLogica();

        public static RegistrodeAsignacionLogica Instancia
        {
            get { return _instancia; }
        }

        // LISTAR ORDENES DE TRASPLANTE
        public List<KeyValuePair<int, string>> ListarOrdenesTrasplante()
        {
            return RegistrodeAsignacionDato.Instancia.ListarOrdenesTrasplante();
        }

        // OBTENER ZONA DE LA ORDEN
        public string ObtenerZonaOrden(int idOrdenTrasplante)
        {
            if (idOrdenTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar una orden de trasplante válida.");

            return RegistrodeAsignacionDato.Instancia.ObtenerZonaOrden(idOrdenTrasplante);
        }

        // LISTAR TRABAJADORES DISPONIBLES
        public List<MantenerTrabajadores> ListarTrabajadoresDisponibles()
        {
            return RegistrodeAsignacionDato.Instancia.ListarTrabajadoresDisponibles();
        }

        // LISTAR MAQUINAS DISPONIBLES
        public List<KeyValuePair<int, string>> ListarMaquinasDisponibles()
        {
            return RegistrodeAsignacionDato.Instancia.ListarMaquinasDisponibles();
        }

        // REGISTRAR ASIGNACION
        public bool RegistrarAsignacion(RegistrodeAsignacion asignacion)
        {
            if (asignacion == null)
                throw new ArgumentNullException(nameof(asignacion));

            if (asignacion.IdOrdenTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar una orden de trasplante.");

            if (asignacion.IdResponsableCampo <= 0)
                throw new ArgumentException("Debe identificar al Responsable de Campo.");

            if (asignacion.IdTrabajadores == null ||
                asignacion.IdTrabajadores.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos un trabajador.");

            if (asignacion.IdMaquinas == null ||
                asignacion.IdMaquinas.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos una máquina.");

            if (asignacion.IdTrabajadores.Any(id => id <= 0))
                throw new ArgumentException("Existe un trabajador seleccionado no válido.");

            if (asignacion.IdMaquinas.Any(id => id <= 0))
                throw new ArgumentException("Existe una máquina seleccionada no válida.");

            // ELIMINAR IDENTIFICADORES REPETIDOS
            asignacion.IdTrabajadores =
                asignacion.IdTrabajadores.Distinct().ToList();

            asignacion.IdMaquinas =
                asignacion.IdMaquinas.Distinct().ToList();

            if (string.IsNullOrWhiteSpace(asignacion.EstadoAsignacion))
                asignacion.EstadoAsignacion = "Registrada";

            if (asignacion.FechaAsignacion == default(DateTime))
                asignacion.FechaAsignacion = DateTime.Now;

            return RegistrodeAsignacionDato.Instancia.RegistrarAsignacion(asignacion);
        }
    }
}
