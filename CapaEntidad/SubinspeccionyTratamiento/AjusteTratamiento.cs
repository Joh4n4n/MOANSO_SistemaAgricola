using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class AjusteTratamiento
    {
        public int idAjuste {  get; set; }

        public int idTratamiento { get; set; }

        public DateTime fechaAjuste { get; set; }

        public string motivoAjuste { get; set; }

        public string detalleAjuste { get; set; }

        public string activo {  get; set; }
    }
}
