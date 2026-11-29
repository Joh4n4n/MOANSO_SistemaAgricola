using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class datMuestraAreaDano
    {
        private static readonly datMuestraAreaDano _instancia = new datMuestraAreaDano();
        public static datMuestraAreaDano Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<MuestraAreaDano> ListarMuestras()
        {
            List<MuestraAreaDano> lista = new List<MuestraAreaDano>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idmuestra, idtratamiento, codigomuestra, fechatoma,
                                      areaafectada, descripcionmuestra, activo
                               FROM muestraareadano
                               ORDER BY idmuestra DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new MuestraAreaDano
                            {
                                idMuestra = dr["idmuestra"] != DBNull.Value ? Convert.ToInt32(dr["idmuestra"]) : 0,
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                codigoMuestra = dr["codigomuestra"]?.ToString() ?? string.Empty,
                                fechaToma = dr["fechatoma"] != DBNull.Value ? Convert.ToDateTime(dr["fechatoma"]) : DateTime.Now,
                                areaAfectada = dr["areaafectada"]?.ToString() ?? string.Empty,
                                descripcionMuestra = dr["descripcionmuestra"]?.ToString() ?? string.Empty,
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarMuestra(MuestraAreaDano obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO muestraareadano
                               (idtratamiento, codigomuestra, fechatoma, areaafectada, descripcionmuestra, activo)
                               VALUES
                               (@idtratamiento, @codigomuestra, @fechatoma, @areaafectada, @descripcionmuestra, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento);
                    cmd.Parameters.AddWithValue("@codigomuestra", (object)obj.codigoMuestra ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechatoma", obj.fechaToma);
                    cmd.Parameters.AddWithValue("@areaafectada", (object)obj.areaAfectada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@descripcionmuestra", (object)obj.descripcionMuestra ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarMuestra(MuestraAreaDano obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE muestraareadano
                               SET idtratamiento = @idtratamiento,
                                   codigomuestra = @codigomuestra,
                                   fechatoma = @fechatoma,
                                   areaafectada = @areaafectada,
                                   descripcionmuestra = @descripcionmuestra,
                                   activo = @activo
                               WHERE idmuestra = @idmuestra;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmuestra", obj.idMuestra);
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento);
                    cmd.Parameters.AddWithValue("@codigomuestra", (object)obj.codigoMuestra ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechatoma", obj.fechaToma);
                    cmd.Parameters.AddWithValue("@areaafectada", (object)obj.areaAfectada ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@descripcionmuestra", (object)obj.descripcionMuestra ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarMuestra(int idMuestra)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE muestraareadano
                               SET activo = 'Inactivo'
                               WHERE idmuestra = @idmuestra;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmuestra", idMuestra);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
