using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class Tratamiento
    {
        public int idTratamiento { get; set; }

        public int idModulo { get; set; }

        public int idDesviacion { get; set; }
        public DateTime fechaRegistro { get; set; }
        public string diagnosticoGeneral { get; set; }
        public string estadoverificacion { get; set; }

        public string activo {  get; set; }
    }
}
