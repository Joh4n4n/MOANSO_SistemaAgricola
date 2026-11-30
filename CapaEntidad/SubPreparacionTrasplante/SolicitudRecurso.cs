using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class SolicitudRecurso
    {
        public int idSolicitud { get; set; }
        public int idUsuario { get; set; }
        public string codigoSolicitud { get; set; }
        public DateTime fechaSolicitud { get; set; }
        public string prioridad { get; set; }
        public string estadoSolicitud { get; set; }
        public string observaciones { get; set; }
        public string activo { get; set; }
        public List<SolicitudRecursoDetalle> recursos { get; set; } = new List<SolicitudRecursoDetalle>();
    }

    public class SolicitudRecursoDetalle
    {
        public string tipoRecurso { get; set; }
        public int idRecurso { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public int cantidad { get; set; }
    }
}
