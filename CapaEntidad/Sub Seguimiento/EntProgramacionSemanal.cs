using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class EntProgramacionSemanal
    {
        public int IdProgramacion { get; set; }

        public int IdModulo { get; set; }

        public DateTime fechaevaluacion { get; set; }

        public string estado { get; set; }

        public string Supervisor { get; set; }
    }
}
