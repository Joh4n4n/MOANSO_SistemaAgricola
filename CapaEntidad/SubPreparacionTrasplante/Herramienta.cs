using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class Herramienta
    {
        public int idHerramienta { get; set; }
        public string codigoHerramienta { get; set; }
        public string nombreHerramienta { get; set; }
        public string unidadMedida { get; set; }
        public int stockDisponible { get; set; }
        public string disponibilidad { get; set; }
        public string activo { get; set; }
    }
}
