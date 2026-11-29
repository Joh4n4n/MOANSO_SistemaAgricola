using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datModuloTurnoCampo
    {
        private static readonly datModuloTurnoCampo _instancia = new datModuloTurnoCampo();
        public static datModuloTurnoCampo Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<ModuloTurnoCampo> ListarModulosTurno()
        {
            List<ModuloTurnoCampo> lista = new List<ModuloTurnoCampo>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idmoduloturno, idmodulo, turno, fechaturno, estadomodulo, activo
                               FROM moduloturnocampo
                               ORDER BY idmoduloturno DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ModuloTurnoCampo
                            {
                                idModuloTurno = dr["idmoduloturno"] != DBNull.Value ? Convert.ToInt32(dr["idmoduloturno"]) : 0,
                                idModulo = dr["idmodulo"] != DBNull.Value ? Convert.ToInt32(dr["idmodulo"]) : 0,
                                turno = dr["turno"]?.ToString() ?? string.Empty,
                                fechaTurno = dr["fechaturno"] != DBNull.Value ? Convert.ToDateTime(dr["fechaturno"]) : DateTime.Now,
                                estadoModulo = dr["estadomodulo"]?.ToString() ?? "Disponible",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarModuloTurno(ModuloTurnoCampo obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO moduloturnocampo
                               (idmodulo, turno, fechaturno, estadomodulo, activo)
                               VALUES
                               (@idmodulo, @turno, @fechaturno, @estadomodulo, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmodulo", obj.idModulo);
                    cmd.Parameters.AddWithValue("@turno", (object)obj.turno ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaturno", obj.fechaTurno);
                    cmd.Parameters.AddWithValue("@estadomodulo", (object)obj.estadoModulo ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarModuloTurno(ModuloTurnoCampo obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE moduloturnocampo
                               SET idmodulo = @idmodulo,
                                   turno = @turno,
                                   fechaturno = @fechaturno,
                                   estadomodulo = @estadomodulo,
                                   activo = @activo
                               WHERE idmoduloturno = @idmoduloturno;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmoduloturno", obj.idModuloTurno);
                    cmd.Parameters.AddWithValue("@idmodulo", obj.idModulo);
                    cmd.Parameters.AddWithValue("@turno", (object)obj.turno ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaturno", obj.fechaTurno);
                    cmd.Parameters.AddWithValue("@estadomodulo", (object)obj.estadoModulo ?? "Disponible");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarModuloTurno(int idModuloTurno)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"UPDATE moduloturnocampo
                               SET activo = 'Inactivo'
                               WHERE idmoduloturno = @idmoduloturno;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmoduloturno", idModuloTurno);

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
