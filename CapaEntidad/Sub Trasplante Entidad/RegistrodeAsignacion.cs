using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.Sub_Trasplante_Entidad
{
    public class RegistrodeAsignacion
    {
        public int idAsignacion { get; set; }
        public int idTrasplante { get; set; }   // FK -> trasplante.idtrasplante
        public int idTrabajador { get; set; }   // FK -> trabajador.idtrabajador
        public DateTime fechaAsignacion { get; set; }
        public string rolCampo { get; set; }
        public string estado { get; set; }
        public string activo { get; set; }
    }
}
