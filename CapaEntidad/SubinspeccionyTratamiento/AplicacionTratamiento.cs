using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class AplicacionTratamiento
    {
        public int idAplicacion {  get; set; }

        public int idTratamiento { get; set; }

        public int idProducto { get; set; }

        public DateTime fechaAplicacion { get; set; }

        public decimal dosisAplicada { get; set; }

        public string observaciones { get; set; }

        public string estadoAplicacion { get; set; }
    }
}
