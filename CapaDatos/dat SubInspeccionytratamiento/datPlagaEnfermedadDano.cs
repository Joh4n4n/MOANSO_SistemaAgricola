using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class datPlagaEnfermedadDano
    {
        private static readonly datPlagaEnfermedadDano _instancia = new datPlagaEnfermedadDano();
        public static datPlagaEnfermedadDano Instancia => _instancia;

        public List<PlagaEnfermedadDano> ListarPlagas()
        {
            List<PlagaEnfermedadDano> lista = new List<PlagaEnfermedadDano>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT plagaenfermedaddanoid, codigo, nombre, categoria, severidad, activo
                               FROM plagaenfermedaddano
                               ORDER BY plagaenfermedaddanoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PlagaEnfermedadDano
                            {
                                idPlagaEnfermedad = dr["plagaenfermedaddanoid"] != DBNull.Value ? Convert.ToInt32(dr["plagaenfermedaddanoid"]) : 0,
                                codigo = dr["codigo"]?.ToString() ?? string.Empty,
                                nombre = dr["nombre"]?.ToString() ?? string.Empty,
                                categoria = dr["categoria"]?.ToString() ?? string.Empty,
                                severidad = dr["severidad"]?.ToString() ?? string.Empty,
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarPlaga(PlagaEnfermedadDano obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO plagaenfermedaddano
                               (codigo, nombre, categoria, severidad, activo)
                               VALUES
                               (@codigo, @nombre, @categoria, @severidad, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigo", (object)obj.codigo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombre", (object)obj.nombre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@categoria", (object)obj.categoria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@severidad", (object)obj.severidad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarPlaga(PlagaEnfermedadDano obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE plagaenfermedaddano
                               SET codigo = @codigo,
                                   nombre = @nombre,
                                   categoria = @categoria,
                                   severidad = @severidad,
                                   activo = @activo
                               WHERE plagaenfermedaddanoid = @plagaenfermedaddanoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@plagaenfermedaddanoid", obj.idPlagaEnfermedad.ToString());
                    cmd.Parameters.AddWithValue("@codigo", (object)obj.codigo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombre", (object)obj.nombre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@categoria", (object)obj.categoria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@severidad", (object)obj.severidad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarPlaga(int idPlagaEnfermedad)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE plagaenfermedaddano
                               SET activo = 'Inactivo'
                               WHERE plagaenfermedaddanoid = @plagaenfermedaddanoid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@plagaenfermedaddanoid", idPlagaEnfermedad.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
