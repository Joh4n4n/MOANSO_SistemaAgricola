using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datInformeEstado
    {
        private static readonly datInformeEstado _instancia = new datInformeEstado();
        public static datInformeEstado Instancia => _instancia;

        public List<InformeEstado> ListarInformes()
        {
            List<InformeEstado> lista = new List<InformeEstado>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT informeestadoid, idmoduloturno, idusuario, fechainforme, condicioncampo,
                                      observaciones, estadoinforme, activo
                               FROM informeestado
                               ORDER BY informeestadoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new InformeEstado
                            {
                                idInformeEstado = dr["informeestadoid"] != DBNull.Value ? Convert.ToInt32(dr["informeestadoid"]) : 0,
                                idModuloTurno = dr["idmoduloturno"] != DBNull.Value ? Convert.ToInt32(dr["idmoduloturno"]) : 0,
                                idUsuario = dr["idusuario"]?.ToString() ?? string.Empty,
                                fechaInforme = dr["fechainforme"] != DBNull.Value ? Convert.ToDateTime(dr["fechainforme"]) : DateTime.Now,
                                condicionCampo = dr["condicioncampo"]?.ToString() ?? string.Empty,
                                observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                                estadoInforme = dr["estadoinforme"]?.ToString() ?? "Registrado",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarInforme(InformeEstado obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO informeestado
                               (idmoduloturno, idusuario, fechainforme, condicioncampo, observaciones, estadoinforme, activo)
                               VALUES
                               (@idmoduloturno, @idusuario, @fechainforme, @condicioncampo, @observaciones, @estadoinforme, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idmoduloturno", obj.idModuloTurno.ToString());
                    cmd.Parameters.AddWithValue("@idusuario", (object)obj.idUsuario ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechainforme", obj.fechaInforme);
                    cmd.Parameters.AddWithValue("@condicioncampo", (object)obj.condicionCampo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@estadoinforme", (object)obj.estadoInforme ?? "Registrado");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
