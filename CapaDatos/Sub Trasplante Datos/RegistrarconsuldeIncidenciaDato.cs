using CapaEntidad.Sub_Trasplante_Entidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.Sub_Trasplante_Datos
{
    public class RegistrarconsuldeIncidenciaDato
    {
        private static readonly RegistrarconsuldeIncidenciaDato _instancia =
            new RegistrarconsuldeIncidenciaDato();

        public static RegistrarconsuldeIncidenciaDato Instancia
        {
            get { return _instancia; }
        }

        // INSERTAR CONSULTA DE INCIDENCIAS
        public bool InsertarConsulta(
            RegistrarconsuldeIncidencia consulta)
        {
            const string sql = @"
                INSERT INTO historial_consulta_incidencias
                (
                    idresponsablecampo,
                    fechaconsulta,
                    criterioconsulta,
                    cantidadresultados
                )
                VALUES
                (
                    @idresponsable,
                    CURRENT_TIMESTAMP,
                    @criterio,
                    @cantidad
                )
                RETURNING idconsultaincidencia, fechaconsulta;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idresponsable",
                    consulta.IdResponsableCampo);

                cmd.Parameters.AddWithValue(
                    "@criterio",
                    consulta.CriterioConsulta);

                cmd.Parameters.AddWithValue(
                    "@cantidad",
                    consulta.CantidadResultados);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        consulta.IdConsultaIncidencia =
                            Convert.ToInt32(dr["idconsultaincidencia"]);

                        consulta.FechaConsulta =
                            Convert.ToDateTime(dr["fechaconsulta"]);

                        return true;
                    }
                }
            }

            return false;
        }

        // LISTAR HISTORIAL DE CONSULTAS
        public List<RegistrarconsuldeIncidencia> ListarHistorialConsultas()
        {
            List<RegistrarconsuldeIncidencia> lista =
                new List<RegistrarconsuldeIncidencia>();

            const string sql = @"
                SELECT
                    idconsultaincidencia,
                    idresponsablecampo,
                    fechaconsulta,
                    criterioconsulta,
                    cantidadresultados
                FROM historial_consulta_incidencias
                ORDER BY fechaconsulta DESC,
                         idconsultaincidencia DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        RegistrarconsuldeIncidencia consulta =
                            new RegistrarconsuldeIncidencia
                            {
                                IdConsultaIncidencia =
                                    Convert.ToInt32(
                                        dr["idconsultaincidencia"]),

                                IdResponsableCampo =
                                    Convert.ToInt32(
                                        dr["idresponsablecampo"]),

                                FechaConsulta =
                                    Convert.ToDateTime(
                                        dr["fechaconsulta"]),

                                CriterioConsulta =
                                    dr["criterioconsulta"]?.ToString()
                                    ?? string.Empty,

                                CantidadResultados =
                                    Convert.ToInt32(
                                        dr["cantidadresultados"])
                            };

                        lista.Add(consulta);
                    }
                }
            }

            return lista;
        }

        // LISTAR HISTORIAL POR RESPONSABLE DE CAMPO
        public List<RegistrarconsuldeIncidencia>
            ListarHistorialPorResponsable(int idResponsableCampo)
        {
            List<RegistrarconsuldeIncidencia> lista =
                new List<RegistrarconsuldeIncidencia>();

            const string sql = @"
                SELECT
                    idconsultaincidencia,
                    idresponsablecampo,
                    fechaconsulta,
                    criterioconsulta,
                    cantidadresultados
                FROM historial_consulta_incidencias
                WHERE idresponsablecampo = @idresponsable
                ORDER BY fechaconsulta DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idresponsable", idResponsableCampo);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        RegistrarconsuldeIncidencia consulta =
                            new RegistrarconsuldeIncidencia
                            {
                                IdConsultaIncidencia =
                                    Convert.ToInt32(
                                        dr["idconsultaincidencia"]),

                                IdResponsableCampo =
                                    Convert.ToInt32(
                                        dr["idresponsablecampo"]),

                                FechaConsulta =
                                    Convert.ToDateTime(
                                        dr["fechaconsulta"]),

                                CriterioConsulta =
                                    dr["criterioconsulta"]?.ToString()
                                    ?? string.Empty,

                                CantidadResultados =
                                    Convert.ToInt32(
                                        dr["cantidadresultados"])
                            };

                        lista.Add(consulta);
                    }
                }
            }

            return lista;
        }
    }
}
    

