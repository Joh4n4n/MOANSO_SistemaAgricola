using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistrarconsuldeIncidencia
    {
        public int idConsulta { get; set; }
        public int idIncidencia { get; set; }   // FK -> incidenciatrasplante.idincidencia
        public DateTime fechaConsulta { get; set; }
        public string resultado { get; set; }
        public string detalle { get; set; }
        public string estado { get; set; }
        public string activo { get; set; }
    }
}
