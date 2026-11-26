using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad.Sub_Seguimiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logTipoIncidenciaSeguimiento
    {
        private static readonly logTipoIncidenciaSeguimiento _instancia = new logTipoIncidenciaSeguimiento();
        public static logTipoIncidenciaSeguimiento Instancia
        {
            get { return _instancia; }
        }
        public List<TipoIncidencia> ListarTiposIncidencia()
        {
            return datTipoIncidenciaSeguimiento.Instancia.ListarTiposIncidencia();
        }

        public TipoIncidencia BuscarTipoIncidenciaPorId(int idTipoIncidencia)
        {
            if (idTipoIncidencia <= 0)
                throw new ArgumentException("El ID del tipo de incidencia debe ser mayor que cero.");

            return datTipoIncidenciaSeguimiento.Instancia.BuscarTipoIncidenciaPorId(idTipoIncidencia);
        }
    }
}
