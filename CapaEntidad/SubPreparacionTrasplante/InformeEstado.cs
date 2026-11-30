using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class InformeEstado
    {
        public int idInformeEstado { get; set; }
        public int idModuloTurno { get; set; }
        public string idUsuario { get; set; }
        public DateTime fechaInforme { get; set; }
        public string condicionCampo { get; set; }
        public string observaciones { get; set; }
        public string estadoInforme { get; set; }
        public string activo { get; set; }
    }
}
