using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logSolicitudRecurso
    {
        private static readonly logSolicitudRecurso _instancia = new logSolicitudRecurso();
        public static logSolicitudRecurso Instancia => _instancia;

        public List<SolicitudRecurso> ListarSolicitudes()
        {
            return datSolicitudRecurso.Instancia.ListarSolicitudes();
        }

        public bool RegistrarSolicitud(SolicitudRecurso obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Los datos de la solicitud no son válidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoSolicitud))
            {
                mensaje = "Debe ingresar el código de la solicitud.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.prioridad))
            {
                mensaje = "Debe seleccionar la prioridad de la solicitud.";
                return false;
            }

            if (obj.recursos == null || obj.recursos.Count == 0)
            {
                mensaje = "Agregue al menos un recurso a la solicitud.";
                return false;
            }

            if (obj.recursos.Any(r => r == null || r.idRecurso <= 0 || r.cantidad <= 0 ||
                                      string.IsNullOrWhiteSpace(r.tipoRecurso)))
            {
                mensaje = "Revise el tipo, recurso y cantidad de cada línea.";
                return false;
            }

            if (obj.fechaSolicitud == default(DateTime))
            {
                obj.fechaSolicitud = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoSolicitud))
            {
                obj.estadoSolicitud = "Pendiente";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            bool ok = datSolicitudRecurso.Instancia.InsertarSolicitud(obj);
            mensaje = ok ? "Solicitud de recursos registrada correctamente." : "No se pudo registrar la solicitud.";
            return ok;
        }
    }
}
