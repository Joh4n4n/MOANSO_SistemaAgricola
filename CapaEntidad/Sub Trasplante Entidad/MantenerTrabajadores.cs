using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class MantenerTrabajadores
    {
        public int IdTrabajador { get; set; }

        public string CodigoTrabajador { get; set; }

        public string Nombres { get; set; } 

        public string Apellidos { get; set; } 

        public string DocumentoIdentidad { get; set; } 

        public string Cargo { get; set; } 

        public bool Estado { get; set; } 

        public DateTime FechaRegistro { get; set; }

        public DateTime? FechaInhabilitacion { get; set; }
    }
}
