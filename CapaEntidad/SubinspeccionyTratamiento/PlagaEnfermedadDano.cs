using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class PlagaEnfermedadDano
    {
        public int idPlagaEnfermedad {  get; set; }

        public string codigo { get; set; }

        public string nombre { get; set; }

        public string categoria { get; set; }

        public string severidad { get; set; }

        public string activo { get; set; }
    }
}
