using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logEvaluacionModuloSeguimiento
    {
        private static readonly logEvaluacionModuloSeguimiento _instancia = new logEvaluacionModuloSeguimiento();

        public static logEvaluacionModuloSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<EntEvaluacionModulo> ListarEvaluacionesRecientes()
        {
            return datEvaluacionModuloSeguimiento.Instancia.ListarEvaluacionesRecientes();
        }

        public bool InsertarEvaluacion(EntEvaluacionModulo eval)
        {
            if (eval == null)
                throw new ArgumentNullException(nameof(eval));

            if (eval.idProgramacion <= 0)
                throw new ArgumentException("Debe seleccionar una programación válida.");

            if (eval.PlantasEvaluadas <= 0)
                throw new ArgumentException("La cantidad de plantas evaluadas debe ser mayor que cero.");

            if (eval.PlantasAfectadas < 0 || eval.Perdidas < 0)
                throw new ArgumentException("Las plantas afectadas y pérdidas no pueden ser negativas.");

            if (eval.PlantasAfectadas > eval.PlantasEvaluadas)
                throw new ArgumentException("Las plantas afectadas no pueden superar a las plantas evaluadas.");

            if (eval.Perdidas > eval.PlantasAfectadas)
                throw new ArgumentException("Las pérdidas no pueden superar a las plantas afectadas.");

            return datEvaluacionModuloSeguimiento.Instancia.InsertarEvaluacion(eval);
        }
    }
}
