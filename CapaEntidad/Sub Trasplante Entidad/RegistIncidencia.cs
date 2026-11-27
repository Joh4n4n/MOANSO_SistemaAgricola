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

        public int IdTipoIncidencia { get; set; }

        public string NombreTipoIncidencia { get; set; } = string.Empty;

        public string ZonaTrasplante { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public string EstadoIncidencia { get; set; } = string.Empty;

        public DateTime? FechaEnvioMantenimiento { get; set; }
    }
}
