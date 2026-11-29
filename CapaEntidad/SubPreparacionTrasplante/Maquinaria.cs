using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class Maquinaria
    {
        public int idMaquinaria { get; set; }
        public string codigoMaquinaria { get; set; }
        public string nombreMaquinaria { get; set; }
        public string tipoMaquinaria { get; set; }
        public string disponibilidad { get; set; }
        public string activo { get; set; }
    }
}
