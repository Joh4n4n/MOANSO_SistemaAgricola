using CapaEntidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datEvaluacionModuloSeguimiento
    {
        private static readonly datEvaluacionModuloSeguimiento _instancia = new datEvaluacionModuloSeguimiento();
        public static datEvaluacionModuloSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<EntEvaluacionModulo> ListarEvaluacionesRecientes()
        {
            List<EntEvaluacionModulo> lista = new List<EntEvaluacionModulo>();
            const string sql = @"
                SELECT enteevaluacionmoduloid AS idevaluacionmodulo, idprogramacion, plantasevaluadas, plantasafectadas, perdidas, observaciones
                FROM enteevaluacionmodulo
                ORDER BY enteevaluacionmoduloid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        EntEvaluacionModulo eval = new EntEvaluacionModulo
                        {
                            idEvaluacion = Convert.ToInt32(dr["idevaluacionmodulo"]),
                            idProgramacion = Convert.ToInt32(dr["idprogramacion"]),
                            PlantasEvaluadas = Convert.ToInt32(dr["plantasevaluadas"]),
                            PlantasAfectadas = Convert.ToInt32(dr["plantasafectadas"]),
                            Perdidas = Convert.ToInt32(dr["perdidas"]),
                            observaciones = dr["observaciones"]?.ToString() ?? string.Empty
                        };
                        lista.Add(eval);
                    }
                }
            }
            return lista;
        }

        public bool InsertarEvaluacion(EntEvaluacionModulo eval)
        {
            const string sql = @"
                INSERT INTO enteevaluacionmodulo (idprogramacion, plantasevaluadas, plantasafectadas, perdidas, observaciones)
                VALUES (@idProgramacion, @plantasEvaluadas, @plantasAfectadas, @perdidas, @observaciones);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idProgramacion", eval.idProgramacion.ToString());
                cmd.Parameters.AddWithValue("@plantasEvaluadas", eval.PlantasEvaluadas);
                cmd.Parameters.AddWithValue("@plantasAfectadas", eval.PlantasAfectadas);
                cmd.Parameters.AddWithValue("@perdidas", eval.Perdidas);
                cmd.Parameters.AddWithValue("@observaciones", (object)eval.observaciones ?? DBNull.Value);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
