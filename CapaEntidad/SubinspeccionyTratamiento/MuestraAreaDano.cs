using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class MuestraAreaDano
    {
        public int idMuestra {  get; set; }

        public int idTratamiento { get; set; }

        public string codigoMuestra { get; set; }

        public DateTime fechaToma { get; set; }

        public string areaAfectada { get; set; }

        public string descripcionMuestra { get; set; }

        public string activo {  get; set; }
    }
}
