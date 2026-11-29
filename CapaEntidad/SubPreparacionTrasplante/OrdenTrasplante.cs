using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class OrdenTrasplante
    {
        public int idOrdenTrasplante { get; set; }
        public int idSolicitud { get; set; }
        public int idInformeEstado { get; set; }
        public int idUsuario { get; set; }
        public string codigoOrden { get; set; }
        public DateTime fechaEmision { get; set; }
        public string observaciones { get; set; }
        public string estadoOrden { get; set; }
        public string activo { get; set; }
    }
}
