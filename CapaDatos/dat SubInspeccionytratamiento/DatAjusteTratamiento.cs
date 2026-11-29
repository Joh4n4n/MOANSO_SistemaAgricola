using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class DatAjusteTratamiento
    {
        private static readonly DatAjusteTratamiento _instancia = new DatAjusteTratamiento();
        public static DatAjusteTratamiento Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<AjusteTratamiento> ListarAjustes()
        {
            List<AjusteTratamiento> lista = new List<AjusteTratamiento>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idajuste, idtratamiento, fechaajuste, motivoajuste, detalleajuste, activo
                               FROM ajustetratamiento
                               ORDER BY idajuste DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AjusteTratamiento
                            {
                                idAjuste = dr["idajuste"] != DBNull.Value ? Convert.ToInt32(dr["idajuste"]) : 0,
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                fechaAjuste = dr["fechaajuste"] != DBNull.Value ? Convert.ToDateTime(dr["fechaajuste"]) : DateTime.Now,
                                motivoAjuste = dr["motivoajuste"]?.ToString() ?? string.Empty,
                                detalleAjuste = dr["detalleajuste"]?.ToString() ?? string.Empty,
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarAjuste(AjusteTratamiento obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO ajustetratamiento
                               (idtratamiento, fechaajuste, motivoajuste, detalleajuste, activo)
                               VALUES
                               (@idtratamiento, @fechaajuste, @motivoajuste, @detalleajuste, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento);
                    cmd.Parameters.AddWithValue("@fechaajuste", obj.fechaAjuste);
                    cmd.Parameters.AddWithValue("@motivoajuste", (object)obj.motivoAjuste ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@detalleajuste", (object)obj.detalleAjuste ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarAjuste(AjusteTratamiento obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE ajustetratamiento
                               SET idtratamiento = @idtratamiento,
                                   fechaajuste = @fechaajuste,
                                   motivoajuste = @motivoajuste,
                                   detalleajuste = @detalleajuste,
                                   activo = @activo
                               WHERE idajuste = @idajuste;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idajuste", obj.idAjuste);
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento);
                    cmd.Parameters.AddWithValue("@fechaajuste", obj.fechaAjuste);
                    cmd.Parameters.AddWithValue("@motivoajuste", (object)obj.motivoAjuste ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@detalleajuste", (object)obj.detalleAjuste ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarAjuste(int idAjuste)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE ajustetratamiento
                               SET activo = 'Inactivo'
                               WHERE idajuste = @idajuste;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idajuste", idAjuste);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
