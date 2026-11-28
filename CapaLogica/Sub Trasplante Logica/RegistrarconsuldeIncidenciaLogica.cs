using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class RegistrarconsuldeIncidenciaLogica
    {
        private static readonly RegistrarconsuldeIncidenciaLogica _instancia =
            new RegistrarconsuldeIncidenciaLogica();

        public static RegistrarconsuldeIncidenciaLogica  Instancia
        {
            get { return _instancia; }
        }

        // INSERTAR CONSULTA
        public bool InsertarConsulta(RegistrarconsuldeIncidencia consulta)
        {
            if (consulta == null)
                throw new ArgumentNullException(nameof(consulta));

            if (consulta.IdResponsableCampo <= 0)
                throw new ArgumentException("Debe identificar al Responsable de Campo.");

            if (consulta.CantidadResultados < 0)
                throw new ArgumentException("La cantidad de resultados no puede ser negativa.");

            if (consulta.FechaConsulta == default(DateTime))
                consulta.FechaConsulta = DateTime.Now;

            return RegistrarconsuldeIncidenciaDato.Instancia.InsertarConsulta(consulta);
        }

        // LISTAR HISTORIAL DE CONSULTAS
        public List<RegistrarconsuldeIncidencia> ListarHistorialConsultas()
        {
            return RegistrarconsuldeIncidenciaDato.Instancia.ListarHistorialConsultas();
        }

        // LISTAR HISTORIAL POR RESPONSABLE
        public List<RegistrarconsuldeIncidencia> ListarHistorialPorResponsable(
            int idResponsableCampo)
        {
            if (idResponsableCampo <= 0)
                throw new ArgumentException("Debe seleccionar un Responsable de Campo válido.");

            return RegistrarconsuldeIncidenciaDato.Instancia.ListarHistorialPorResponsable(
                idResponsableCampo);
        }
    }
}
