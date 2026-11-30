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

        public List<MuestraAreaDano> ListarMuestras()
        {
            List<MuestraAreaDano> lista = new List<MuestraAreaDano>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT muestraareadanoid, idtratamiento, codigomuestra, fechatoma,
                                      areaafectada, descripcionmuestra, activo
                               FROM muestraareadano
                               ORDER BY muestraareadanoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new MuestraAreaDano
                            {
                                idMuestra = dr["muestraareadanoid"] != DBNull.Value ? Convert.ToInt32(dr["muestraareadanoid"]) : 0,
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO muestraareadano
                               (idtratamiento, codigomuestra, fechatoma, areaafectada, descripcionmuestra, activo)
                               VALUES
                               (@idtratamiento, @codigomuestra, @fechatoma, @areaafectada, @descripcionmuestra, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento.ToString());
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE muestraareadano
                               SET idtratamiento = @idtratamiento,
                                   codigomuestra = @codigomuestra,
                                   fechatoma = @fechatoma,
                                   areaafectada = @areaafectada,
                                   descripcionmuestra = @descripcionmuestra,
                                   activo = @activo
                               WHERE muestraareadanoid = @muestraareadanoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@muestraareadanoid", obj.idMuestra.ToString());
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento.ToString());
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE muestraareadano
                               SET activo = 'Inactivo'
                               WHERE muestraareadanoid = @muestraareadanoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@muestraareadanoid", idMuestra.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
