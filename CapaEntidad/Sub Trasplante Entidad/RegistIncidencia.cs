using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistIncidencia
    {
        public int IdIncidencia { get; set; }

        public int IdTrasplante { get; set; }

        public int IdOperadorMaquinaria { get; set; }

        public string ZonaTrasplante { get; set; } 

        public string Descripcion { get; set; } 

        public DateTime FechaRegistro { get; set; }

        public string EstadoIncidencia { get; set; }

        public DateTime? FechaEnvioMantenimiento { get; set; }
    }
}
