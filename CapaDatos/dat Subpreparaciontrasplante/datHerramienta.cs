using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datHerramienta
    {
        private static readonly datHerramienta _instancia = new datHerramienta();
        public static datHerramienta Instancia => _instancia;

        public List<Herramienta> ListarHerramientas()
        {
            List<Herramienta> lista = new List<Herramienta>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT herramientaid, codigoherramienta, nombreherramienta, unidadmedida,
                                      stockdisponible, disponibilidad, activo
                               FROM herramienta
                               ORDER BY herramientaid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Herramienta
                            {
                                idHerramienta = dr["herramientaid"] != DBNull.Value ? Convert.ToInt32(dr["herramientaid"]) : 0,
                                codigoHerramienta = dr["codigoherramienta"]?.ToString() ?? string.Empty,
                                nombreHerramienta = dr["nombreherramienta"]?.ToString() ?? string.Empty,
                                unidadMedida = dr["unidadmedida"]?.ToString() ?? string.Empty,
                                stockDisponible = dr["stockdisponible"] != DBNull.Value ? Convert.ToInt32(dr["stockdisponible"]) : 0,
                                disponibilidad = dr["disponibilidad"]?.ToString() ?? "Disponible",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarHerramienta(Herramienta obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO herramienta
                               (codigoherramienta, nombreherramienta, unidadmedida, stockdisponible, disponibilidad, activo)
                               VALUES
                               (@codigoherramienta, @nombreherramienta, @unidadmedida, @stockdisponible, @disponibilidad, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigoherramienta", (object)obj.codigoHerramienta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreherramienta", (object)obj.nombreHerramienta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unidadmedida", (object)obj.unidadMedida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stockdisponible", obj.stockDisponible);
                    cmd.Parameters.AddWithValue("@disponibilidad", (object)obj.disponibilidad ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarHerramienta(Herramienta obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE herramienta
                               SET codigoherramienta = @codigoherramienta,
                                   nombreherramienta = @nombreherramienta,
                                   unidadmedida = @unidadmedida,
                                   stockdisponible = @stockdisponible,
                                   disponibilidad = @disponibilidad,
                                   activo = @activo
                               WHERE herramientaid = @herramientaid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@herramientaid", obj.idHerramienta.ToString());
                    cmd.Parameters.AddWithValue("@codigoherramienta", (object)obj.codigoHerramienta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreherramienta", (object)obj.nombreHerramienta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unidadmedida", (object)obj.unidadMedida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stockdisponible", obj.stockDisponible);
                    cmd.Parameters.AddWithValue("@disponibilidad", (object)obj.disponibilidad ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarHerramienta(int idHerramienta)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE herramienta
                               SET activo = 'Inactivo'
                               WHERE herramientaid = @herramientaid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@herramientaid", idHerramienta.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
