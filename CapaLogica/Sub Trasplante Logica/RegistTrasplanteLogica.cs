using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class RegistTrasplanteLogica
    {
        private static readonly RegistTrasplanteLogica _instancia =
            new RegistTrasplanteLogica();

        public static RegistTrasplanteLogica Instancia
        {
            get { return _instancia; }
        }

        // LISTAR ASIGNACIONES PENDIENTES
        public List<RegistTrasplante> ListarAsignacionesPendientes(
            int idOperadorMaquinaria)
        {
            if (idOperadorMaquinaria <= 0)
                throw new ArgumentException("Debe seleccionar un operador de maquinaria válido.");

            return RegistTrasplanteDato.Instancia.ListarAsignacionesPendientes(
                idOperadorMaquinaria);
        }

        // OBTENER ASIGNACION POR ID
        public RegistTrasplante ObtenerAsignacionPorId(
            int idAsignacion, int idOperadorMaquinaria)
        {
            if (idAsignacion <= 0)
                throw new ArgumentException("Debe seleccionar una asignación válida.");

            if (idOperadorMaquinaria <= 0)
                throw new ArgumentException("Debe identificar al operador de maquinaria.");

            return RegistTrasplanteDato.Instancia.ObtenerAsignacionPorId(
                idAsignacion, idOperadorMaquinaria);
        }

        // INSERTAR TRASPLANTE
        public bool InsertarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));

            if (trasplante.IdAsignacion <= 0)
                throw new ArgumentException("Debe seleccionar una asignación válida.");

            if (trasplante.IdOperadorMaquinaria <= 0)
                throw new ArgumentException("Debe identificar al operador de maquinaria.");

            if (trasplante.CantidadPlantasTrasplantadas <= 0)
                throw new ArgumentException("La cantidad de plantas trasplantadas debe ser mayor que cero.");

            if (trasplante.FechaEjecucion == default(DateTime))
                trasplante.FechaEjecucion = DateTime.Now;

            if (string.IsNullOrWhiteSpace(trasplante.EstadoTrasplante))
                trasplante.EstadoTrasplante = "En ejecución";

            return RegistTrasplanteDato.Instancia.InsertarTrasplante(trasplante);
        }

        // REGISTRAR FINALIZACION
        public bool RegistrarFinalizacion(int idTrasplante)
        {
            if (idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            return RegistTrasplanteDato.Instancia.RegistrarFinalizacion(
                idTrasplante);
        }
    }
}
