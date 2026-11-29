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

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<PlagaEnfermedadDano> ListarPlagas()
        {
            List<PlagaEnfermedadDano> lista = new List<PlagaEnfermedadDano>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idplagaenfermedad, codigo, nombre, categoria, severidad, activo
                               FROM plagaenfermedaddano
                               ORDER BY idplagaenfermedad DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PlagaEnfermedadDano
                            {
                                idPlagaEnfermedad = dr["idplagaenfermedad"] != DBNull.Value ? Convert.ToInt32(dr["idplagaenfermedad"]) : 0,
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
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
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
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE plagaenfermedaddano
                               SET codigo = @codigo,
                                   nombre = @nombre,
                                   categoria = @categoria,
                                   severidad = @severidad,
                                   activo = @activo
                               WHERE idplagaenfermedad = @idplagaenfermedad;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idplagaenfermedad", obj.idPlagaEnfermedad);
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
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE plagaenfermedaddano
                               SET activo = 'Inactivo'
                               WHERE idplagaenfermedad = @idplagaenfermedad;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idplagaenfermedad", idPlagaEnfermedad);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
