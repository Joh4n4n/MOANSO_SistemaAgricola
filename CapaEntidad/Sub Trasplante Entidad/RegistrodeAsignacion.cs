using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistrodeAsignacion
    {
        public int IdAsignacion { get; set; }

        public int IdOrdenTrasplante { get; set; }

        public int IdResponsableCampo { get; set; }

        public DateTime FechaAsignacion { get; set; }

        public string EstadoAsignacion { get; set; }
    }
}
