using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class datTratamiento
    {
        private static readonly datTratamiento _instancia = new datTratamiento();
        public static datTratamiento Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<Tratamiento> ListarTratamientos()
        {
            List<Tratamiento> lista = new List<Tratamiento>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idtratamiento, idmodulo, iddesviacion, fecharegistro,
                                      diagnosticogeneral, estadoverificacion, activo
                               FROM tratamiento
                               ORDER BY idtratamiento DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Tratamiento
                            {
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                idModulo = dr["idmodulo"] != DBNull.Value ? Convert.ToInt32(dr["idmodulo"]) : 0,
                                idDesviacion = dr["iddesviacion"] != DBNull.Value ? Convert.ToInt32(dr["iddesviacion"]) : 0,
                                fechaRegistro = dr["fecharegistro"] != DBNull.Value ? Convert.ToDateTime(dr["fecharegistro"]) : DateTime.Now,
                                diagnosticoGeneral = dr["diagnosticogeneral"]?.ToString() ?? string.Empty,
                                estadoverificacion = dr["estadoverificacion"]?.ToString() ?? "Pendiente",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarTratamiento(Tratamiento obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO tratamiento
                               (idmodulo, iddesviacion, fecharegistro, diagnosticogeneral, estadoverificacion, activo)
                               VALUES
                               (@idmodulo, @iddesviacion, @fecharegistro, @diagnosticogeneral, @estadoverificacion, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmodulo", obj.idModulo);
                    cmd.Parameters.AddWithValue("@iddesviacion", obj.idDesviacion);
                    cmd.Parameters.AddWithValue("@fecharegistro", obj.fechaRegistro);
                    cmd.Parameters.AddWithValue("@diagnosticogeneral", (object)obj.diagnosticoGeneral ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@estadoverificacion", (object)obj.estadoverificacion ?? "Pendiente");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ActualizarEstadoVerificacion(int idTratamiento, string estadoVerificacion)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE tratamiento
                               SET estadoverificacion = @estadoverificacion
                               WHERE idtratamiento = @idtratamiento;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@estadoverificacion", estadoVerificacion);
                    cmd.Parameters.AddWithValue("@idtratamiento", idTratamiento);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
