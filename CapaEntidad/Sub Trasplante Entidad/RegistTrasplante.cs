using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistTrasplante
    {
        public int IdTrasplante { get; set; }

        public int IdAsignacion { get; set; }

        public int IdOperadorMaquinaria { get; set; }

        public DateTime FechaEjecucion { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public string EstadoTrasplante { get; set; } 

        public string Observaciones { get; set; } 
    }
}
