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

        public List<Tratamiento> ListarTratamientos()
        {
            List<Tratamiento> lista = new List<Tratamiento>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT tratamientoid, idmodulo, iddesviacion, fecharegistro,
                                      diagnosticogeneral, estadoverificacion, activo
                               FROM tratamiento
                               ORDER BY tratamientoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Tratamiento
                            {
                                idTratamiento = dr["tratamientoid"] != DBNull.Value ? Convert.ToInt32(dr["tratamientoid"]) : 0,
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO tratamiento
                               (idmodulo, iddesviacion, fecharegistro, diagnosticogeneral, estadoverificacion, activo)
                               VALUES
                               (@idmodulo, @iddesviacion, @fecharegistro, @diagnosticogeneral, @estadoverificacion, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmodulo", obj.idModulo.ToString());
                    cmd.Parameters.AddWithValue("@iddesviacion", obj.idDesviacion.ToString());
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE tratamiento
                               SET estadoverificacion = @estadoverificacion
                               WHERE tratamientoid = @tratamientoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@estadoverificacion", estadoVerificacion);
                    cmd.Parameters.AddWithValue("@tratamientoid", idTratamiento.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
