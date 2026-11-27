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

        public int IdOrdenTrasplante { get; set; }

        public int IdOperadorMaquinaria { get; set; }

        public string CodigoOrden { get; set; } = string.Empty;

        public string ZonaTrasplante { get; set; } = string.Empty;

        public string MaquinasAsignadas { get; set; } = string.Empty;

        public string NombreOperador { get; set; } = string.Empty;

        public DateTime FechaEjecucion { get; set; }

        public int CantidadPlantasTrasplantadas { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public string EstadoTrasplante { get; set; } = string.Empty;

        public string Observaciones { get; set; } = string.Empty;
    }
}
