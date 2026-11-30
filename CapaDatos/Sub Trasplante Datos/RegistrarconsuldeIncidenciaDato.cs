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
        public bool InsertarConsulta(RegistrarconsuldeIncidencia consulta)
        {
            if (consulta == null)
                throw new ArgumentNullException(nameof(consulta));

            const string sql = @"
                INSERT INTO registrarconsuldeincidencia
                (
                    idincidencia,
                    fechaconsulta,
                    resultado,
                    detalle,
                    estado,
                    activo
                )
                VALUES
                (
                    @idincidencia,
                    @fechaconsulta,
                    @resultado,
                    @detalle,
                    @estado,
                    @activo
                )
                RETURNING registrarconsuldeincidenciaid AS idconsulta, fechaconsulta;";

            DateTime fecha = consulta.fechaConsulta == default(DateTime)
                ? DateTime.Now
                : consulta.fechaConsulta;

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idincidencia", consulta.idIncidencia.ToString());
                cmd.Parameters.AddWithValue("@fechaconsulta", fecha);
                cmd.Parameters.AddWithValue("@resultado",
                    (object)consulta.resultado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@detalle",
                    (object)consulta.detalle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado",
                    string.IsNullOrWhiteSpace(consulta.estado) ? "Consultada" : consulta.estado);
                cmd.Parameters.AddWithValue("@activo",
                    string.IsNullOrWhiteSpace(consulta.activo) ? "Activo" : consulta.activo);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        consulta.idConsulta = Convert.ToInt32(dr["idconsulta"]);
                        consulta.fechaConsulta = Convert.ToDateTime(dr["fechaconsulta"]);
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
                    registrarconsuldeincidenciaid AS idconsulta,
                    idincidencia,
                    fechaconsulta,
                    resultado,
                    detalle,
                    estado,
                    activo
                FROM registrarconsuldeincidencia
                WHERE activo = 'Activo'
                ORDER BY fechaconsulta DESC, registrarconsuldeincidenciaid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new RegistrarconsuldeIncidencia
                        {
                            idConsulta = dr["idconsulta"] != DBNull.Value
                                ? Convert.ToInt32(dr["idconsulta"])
                                : 0,
                            idIncidencia = dr["idincidencia"] != DBNull.Value
                                ? Convert.ToInt32(dr["idincidencia"])
                                : 0,
                            fechaConsulta = dr["fechaconsulta"] != DBNull.Value
                                ? Convert.ToDateTime(dr["fechaconsulta"])
                                : DateTime.Now,
                            resultado = dr["resultado"]?.ToString() ?? string.Empty,
                            detalle = dr["detalle"]?.ToString() ?? string.Empty,
                            estado = dr["estado"]?.ToString() ?? "Consultada",
                            activo = dr["activo"]?.ToString() ?? "Activo"
                        });
                    }
                }
            }

            return lista;
        }

        // LISTAR HISTORIAL POR INCIDENCIA
        public List<RegistrarconsuldeIncidencia> ListarHistorialPorIncidencia(int idIncidencia)
        {
            List<RegistrarconsuldeIncidencia> lista =
                new List<RegistrarconsuldeIncidencia>();

            const string sql = @"
                SELECT
                    registrarconsuldeincidenciaid AS idconsulta,
                    idincidencia,
                    fechaconsulta,
                    resultado,
                    detalle,
                    estado,
                    activo
                FROM registrarconsuldeincidencia
                WHERE idincidencia = @idincidencia
                  AND activo = 'Activo'
                ORDER BY fechaconsulta DESC, registrarconsuldeincidenciaid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idincidencia", idIncidencia.ToString());

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new RegistrarconsuldeIncidencia
                        {
                            idConsulta = dr["idconsulta"] != DBNull.Value
                                ? Convert.ToInt32(dr["idconsulta"])
                                : 0,
                            idIncidencia = dr["idincidencia"] != DBNull.Value
                                ? Convert.ToInt32(dr["idincidencia"])
                                : 0,
                            fechaConsulta = dr["fechaconsulta"] != DBNull.Value
                                ? Convert.ToDateTime(dr["fechaconsulta"])
                                : DateTime.Now,
                            resultado = dr["resultado"]?.ToString() ?? string.Empty,
                            detalle = dr["detalle"]?.ToString() ?? string.Empty,
                            estado = dr["estado"]?.ToString() ?? "Consultada",
                            activo = dr["activo"]?.ToString() ?? "Activo"
                        });
                    }
                }
            }

            return lista;
        }
    }
}
    

