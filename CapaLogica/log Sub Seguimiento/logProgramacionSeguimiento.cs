using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logProgramacionSeguimiento
    {
        private static readonly logProgramacionSeguimiento _instancia = new logProgramacionSeguimiento();
        public static logProgramacionSeguimiento Instancia
        {
            get { return _instancia; }
        }


        // Listado
        public List<EntProgramacionSemanal> ListarProgramacion()
        {
            return datProgramacionSeguimiento.Instancia.ListarProgramacion();
        }

        // Inserta
        public bool InsertarProgramacion(EntProgramacionSemanal prog)
        {
            return datProgramacionSeguimiento.Instancia.InsertarProgramacion(prog);
        }

        
    }
}
