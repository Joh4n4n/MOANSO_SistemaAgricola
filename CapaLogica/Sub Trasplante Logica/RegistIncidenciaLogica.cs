using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class RegistIncidenciaLogica
    {
        private static readonly RegistIncidenciaLogica _instancia =
            new RegistIncidenciaLogica();

        public static RegistIncidenciaLogica Instancia
        {
            get { return _instancia; }
        }

        // LISTAR TIPOS DE INCIDENCIA
        public List<string> ListarTiposIncidencia()
        {
            return RegistIncidenciaDato.Instancia.ListarTiposIncidencia();
        }

        // LISTAR TODAS LAS INCIDENCIAS
        public List<RegistIncidencia> ListarIncidencias()
        {
            return RegistIncidenciaDato.Instancia.ListarIncidencias();
        }

        // LISTAR INCIDENCIAS POR TRASPLANTE
        public List<RegistIncidencia> ListarIncidenciasPorTrasplante(
            int idTrasplante)
        {
            if (idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            return RegistIncidenciaDato.Instancia.ListarIncidenciasPorTrasplante(idTrasplante);
        }

        // INSERTAR INCIDENCIA
        public bool InsertarIncidencia(RegistIncidencia incidencia)
        {
            if (incidencia == null)
                throw new ArgumentNullException(nameof(incidencia));

            if (incidencia.idTrasplante <= 0)
                throw new ArgumentException("Debe asociar la incidencia a un trasplante válido.");

            if (string.IsNullOrWhiteSpace(incidencia.tipoIncidencia))
                throw new ArgumentException("Debe seleccionar o ingresar un tipo de incidencia.");

            if (string.IsNullOrWhiteSpace(incidencia.descripcion))
                throw new ArgumentException("La descripción de la incidencia es obligatoria.");

            if (incidencia.fechaIncidencia == default(DateTime))
                incidencia.fechaIncidencia = DateTime.Now;

            if (string.IsNullOrWhiteSpace(incidencia.gravedad))
                incidencia.gravedad = "Media";

            if (string.IsNullOrWhiteSpace(incidencia.estado))
                incidencia.estado = "Abierta";

            if (string.IsNullOrWhiteSpace(incidencia.activo))
                incidencia.activo = "Activo";

            return RegistIncidenciaDato.Instancia.InsertarIncidencia(incidencia);
        }

        // ENVIAR INCIDENCIA A MANTENIMIENTO
        public bool EnviarIncidenciaMantenimiento(int idIncidencia)
        {
            if (idIncidencia <= 0)
                throw new ArgumentException("Debe seleccionar una incidencia válida.");

            return RegistIncidenciaDato.Instancia.EnviarIncidenciaMantenimiento(idIncidencia);
        }
    }
}
