using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad.Sub_Seguimiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logCaracteristicasEvaluacionSeguimiento
    {
        private static readonly logCaracteristicasEvaluacionSeguimiento _instancia = new logCaracteristicasEvaluacionSeguimiento();

        public static logCaracteristicasEvaluacionSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<CaracteristicasEvaluacion> ListarCaracteristicasEvaluacion()
        {
            return datCaracteristicasEvaluacionSeguimiento.Instancia.ListarCaracteristicasEvaluacion();
        }
    }
}
