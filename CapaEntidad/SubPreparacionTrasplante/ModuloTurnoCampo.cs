using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubPreparacionTrasplante
{
    public class ModuloTurnoCampo
    {
        public int idModuloTurno { get; set; }
        public int idModulo { get; set; }
        public string turno { get; set; }
        public DateTime fechaTurno { get; set; }
        public string estadoModulo { get; set; }
        public string activo { get; set; }
    }
}
