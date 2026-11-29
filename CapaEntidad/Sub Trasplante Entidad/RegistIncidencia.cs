using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistIncidencia
    {
        public int idIncidencia { get; set; }
        public int idTrasplante { get; set; }   // FK -> trasplante.idtrasplante
        public int? idTrabajador { get; set; }  // FK opcional -> trabajador.idtrabajador
        public DateTime fechaIncidencia { get; set; }
        public string tipoIncidencia { get; set; }
        public string descripcion { get; set; }
        public string gravedad { get; set; }
        public string estado { get; set; }
        public string activo { get; set; }
    }
}
