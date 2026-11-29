using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datMaquinaria
    {
        private static readonly datMaquinaria _instancia = new datMaquinaria();
        public static datMaquinaria Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<Maquinaria> ListarMaquinarias()
        {
            List<Maquinaria> lista = new List<Maquinaria>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idmaquinaria, codigomaquinaria, nombremaquinaria, tipomaquinaria,
                                      disponibilidad, activo
                               FROM maquinaria
                               ORDER BY idmaquinaria DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Maquinaria
                            {
                                idMaquinaria = dr["idmaquinaria"] != DBNull.Value ? Convert.ToInt32(dr["idmaquinaria"]) : 0,
                                codigoMaquinaria = dr["codigomaquinaria"]?.ToString() ?? string.Empty,
                                nombreMaquinaria = dr["nombremaquinaria"]?.ToString() ?? string.Empty,
                                tipoMaquinaria = dr["tipomaquinaria"]?.ToString() ?? string.Empty,
                                disponibilidad = dr["disponibilidad"]?.ToString() ?? "Disponible",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarMaquinaria(Maquinaria obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO maquinaria
                               (codigomaquinaria, nombremaquinaria, tipomaquinaria, disponibilidad, activo)
                               VALUES
                               (@codigomaquinaria, @nombremaquinaria, @tipomaquinaria, @disponibilidad, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigomaquinaria", (object)obj.codigoMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombremaquinaria", (object)obj.nombreMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipomaquinaria", (object)obj.tipoMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@disponibilidad", (object)obj.disponibilidad ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarMaquinaria(Maquinaria obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE maquinaria
                               SET codigomaquinaria = @codigomaquinaria,
                                   nombremaquinaria = @nombremaquinaria,
                                   tipomaquinaria = @tipomaquinaria,
                                   disponibilidad = @disponibilidad,
                                   activo = @activo
                               WHERE idmaquinaria = @idmaquinaria;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmaquinaria", obj.idMaquinaria);
                    cmd.Parameters.AddWithValue("@codigomaquinaria", (object)obj.codigoMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombremaquinaria", (object)obj.nombreMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipomaquinaria", (object)obj.tipoMaquinaria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@disponibilidad", (object)obj.disponibilidad ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarMaquinaria(int idMaquinaria)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE maquinaria
                               SET activo = 'Inactivo'
                               WHERE idmaquinaria = @idmaquinaria;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmaquinaria", idMaquinaria);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
