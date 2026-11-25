using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad.Sub_Seguimiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logDesviacionesSeguimiento
    {
        private static readonly logDesviacionesSeguimiento _instancia = new logDesviacionesSeguimiento();

        public static logDesviacionesSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<Desviacion> ListarDesviaciones()
        {
            return datDesviacionesSeguimiento.Instancia.ListarDesviaciones();
        }

        public List<Desviacion> ListarDesviacionesPorTipo(int idTipoIncidencia)
        {
            if (idTipoIncidencia <= 0)
                throw new ArgumentException("Debe seleccionar un tipo de incidencia válido.");

            return datDesviacionesSeguimiento.Instancia.ListarDesviacionesPorTipo(idTipoIncidencia);
        }

        public bool InsertarDesviacion(Desviacion desv)
        {
            if (desv == null)
                throw new ArgumentNullException(nameof(desv));

            if (desv.IdTipoIncidencia <= 0)
                throw new ArgumentException("Debe seleccionar un tipo de incidencia.");

            if (desv.IdEvaluacion <= 0)
                throw new ArgumentException("Debe asociar la desviación a una evaluación válida.");

            if (string.IsNullOrWhiteSpace(desv.Descripcion))
                throw new ArgumentException("La descripción de la desviación es obligatoria.");

            if (desv.fecRegistro == default(DateTime))
                desv.fecRegistro = DateTime.Now;

            return datDesviacionesSeguimiento.Instancia.InsertarDesviacion(desv);
        }
    }
}
