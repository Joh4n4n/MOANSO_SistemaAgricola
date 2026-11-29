using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistTrasplante
    {
        public int idTrasplante { get; set; }
        public string codigoTrasplante { get; set; }
        public int idModulo { get; set; }
        public DateTime fechaTrasplante { get; set; }
        public int cantidadPlantas { get; set; }
        public string observaciones { get; set; }
        public string estado { get; set; }
        public string activo { get; set; }
    }
}
