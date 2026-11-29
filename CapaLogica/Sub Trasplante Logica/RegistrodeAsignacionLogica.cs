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

        // OBTENER ZONA / MODULO DE LA ORDEN
        public string ObtenerZonaOrden(int idTrasplante)
        {
            if (idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar una orden de trasplante válida.");

            return RegistrodeAsignacionDato.Instancia.ObtenerZonaOrden(idTrasplante);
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
        public bool RegistrarAsignacion(
            RegistrodeAsignacion asignacion,
            IEnumerable<int> idsTrabajadores,
            IEnumerable<int> idsMaquinas)
        {
            if (asignacion == null)
                throw new ArgumentNullException(nameof(asignacion));

            if (asignacion.idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar una orden de trasplante.");

            List<int> trabajadoresLimpiados = idsTrabajadores?
                .Where(id => id > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            List<int> maquinasLimpiadas = idsMaquinas?
                .Where(id => id > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            if (trabajadoresLimpiados.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos un trabajador válido.");

            if (maquinasLimpiadas.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos una máquina válida.");

            if (string.IsNullOrWhiteSpace(asignacion.estado))
                asignacion.estado = "Asignado";

            if (string.IsNullOrWhiteSpace(asignacion.activo))
                asignacion.activo = "Activo";

            if (asignacion.fechaAsignacion == default(DateTime))
                asignacion.fechaAsignacion = DateTime.Now;

            return RegistrodeAsignacionDato.Instancia.RegistrarAsignacion(
                asignacion,
                trabajadoresLimpiados,
                maquinasLimpiadas);
        }
    }
}
