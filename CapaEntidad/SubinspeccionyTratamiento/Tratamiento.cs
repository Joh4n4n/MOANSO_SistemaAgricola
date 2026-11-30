using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class Tratamiento
    {
        public int idTratamiento { get; set; }

        public int idModulo { get; set; }

        public int idDesviacion { get; set; }
        public DateTime fechaRegistro { get; set; }
        public string diagnosticoGeneral { get; set; }
        public string estadoverificacion { get; set; }

        public string activo {  get; set; }
        public List<TratamientoPlaga> plagas { get; set; } = new List<TratamientoPlaga>();
        public List<TratamientoProducto> productos { get; set; } = new List<TratamientoProducto>();
    }

    public class TratamientoPlaga
    {
        public int idPlagaEnfermedad { get; set; }
    }

    public class TratamientoProducto
    {
        public int idProducto { get; set; }
        public string dosisPropuesta { get; set; }
    }
}
