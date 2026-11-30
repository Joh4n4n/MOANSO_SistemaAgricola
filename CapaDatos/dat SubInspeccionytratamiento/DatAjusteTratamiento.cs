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

        public List<AjusteTratamiento> ListarAjustes()
        {
            List<AjusteTratamiento> lista = new List<AjusteTratamiento>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT ajustetratamientoid, idtratamiento, fechaajsute, motivoajuste, detalleajuste, activo
                               FROM ajustetratamiento
                               ORDER BY ajustetratamientoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AjusteTratamiento
                            {
                                idAjuste = dr["ajustetratamientoid"] != DBNull.Value ? Convert.ToInt32(dr["ajustetratamientoid"]) : 0,
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                fechaAjuste = dr["fechaajsute"] != DBNull.Value ? Convert.ToDateTime(dr["fechaajsute"]) : DateTime.Now,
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO ajustetratamiento
                               (idtratamiento, fechaajsute, motivoajuste, detalleajuste, activo)
                               VALUES
                               (@idtratamiento, @fechaajsute, @motivoajuste, @detalleajuste, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento.ToString());
                    cmd.Parameters.AddWithValue("@fechaajsute", obj.fechaAjuste);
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE ajustetratamiento
                               SET idtratamiento = @idtratamiento,
                                   fechaajsute = @fechaajsute,
                                   motivoajuste = @motivoajuste,
                                   detalleajuste = @detalleajuste,
                                   activo = @activo
                               WHERE ajustetratamientoid = @ajustetratamientoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@ajustetratamientoid", obj.idAjuste.ToString());
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento.ToString());
                    cmd.Parameters.AddWithValue("@fechaajsute", obj.fechaAjuste);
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE ajustetratamiento
                               SET activo = 'Inactivo'
                               WHERE ajustetratamientoid = @ajustetratamientoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@ajustetratamientoid", idAjuste.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
