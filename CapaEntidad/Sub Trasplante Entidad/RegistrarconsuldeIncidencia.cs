using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistrarconsuldeIncidencia
    {
        public int IdConsultaIncidencia { get; set; }

        public int IdResponsableCampo { get; set; }

        public DateTime FechaConsulta { get; set; }

        public string CriterioConsulta { get; set; } = string.Empty;

        public int CantidadResultados { get; set; }
    }
}
