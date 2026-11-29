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

        public static RegistrarconsuldeIncidenciaLogica Instancia
        {
            get { return _instancia; }
        }

        // INSERTAR CONSULTA
        public bool InsertarConsulta(RegistrarconsuldeIncidencia consulta)
        {
            if (consulta == null)
                throw new ArgumentNullException(nameof(consulta));

            if (consulta.idIncidencia <= 0)
                throw new ArgumentException("Debe seleccionar una incidencia válida.");

            if (string.IsNullOrWhiteSpace(consulta.resultado))
                throw new ArgumentException("Debe ingresar el resultado de la consulta.");

            if (consulta.fechaConsulta == default(DateTime))
                consulta.fechaConsulta = DateTime.Now;

            if (string.IsNullOrWhiteSpace(consulta.estado))
                consulta.estado = "Consultada";

            if (string.IsNullOrWhiteSpace(consulta.activo))
                consulta.activo = "Activo";

            return RegistrarconsuldeIncidenciaDato.Instancia.InsertarConsulta(consulta);
        }

        // LISTAR HISTORIAL DE CONSULTAS
        public List<RegistrarconsuldeIncidencia> ListarHistorialConsultas()
        {
            return RegistrarconsuldeIncidenciaDato.Instancia.ListarHistorialConsultas();
        }

        // LISTAR HISTORIAL POR INCIDENCIA
        public List<RegistrarconsuldeIncidencia> ListarHistorialPorIncidencia(
            int idIncidencia)
        {
            if (idIncidencia <= 0)
                throw new ArgumentException("Debe seleccionar una incidencia válida.");

            return RegistrarconsuldeIncidenciaDato.Instancia.ListarHistorialPorIncidencia(
                idIncidencia);
        }
    }
}
