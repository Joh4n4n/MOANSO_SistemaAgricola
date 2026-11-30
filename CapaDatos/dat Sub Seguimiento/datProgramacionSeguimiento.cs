using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using CapaEntidad;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datProgramacionSeguimiento
    {
        
        private static readonly datProgramacionSeguimiento _instancia = new datProgramacionSeguimiento();

        public static datProgramacionSeguimiento Instancia
        {
            get { return datProgramacionSeguimiento._instancia; }
        }

        public List<EntProgramacionSemanal> ListarProgramacion()
        {
            List<EntProgramacionSemanal> lista = new List<EntProgramacionSemanal>();
            const string sql = @"
            SELECT entprogramacionsemanalid AS idprogramacion, fechaevaluacion, idmodulo, estado, supervisor
            FROM entprogramacionsemanal
            ORDER BY entprogramacionsemanalid;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        EntProgramacionSemanal prog = new EntProgramacionSemanal
                        {
                            IdProgramacion = Convert.ToInt32(dr["idprogramacion"]),
                            fechaevaluacion = Convert.ToDateTime(dr["fechaevaluacion"]),
                            IdModulo = Convert.ToInt32(dr["idmodulo"]),
                            estado = dr["estado"]?.ToString() ?? string.Empty,
                            Supervisor = dr["supervisor"]?.ToString() ?? string.Empty
                        };
                        lista.Add(prog);
                    }
                }
            }

            return lista;
        }

        public bool InsertarProgramacion(EntProgramacionSemanal prog)
        {
            const string sql = @"
            INSERT INTO entprogramacionsemanal (fechaevaluacion, idmodulo, estado, supervisor)
            VALUES (@fechaevaluacion, @idModulo, @estado, @supervisor);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@fechaevaluacion", prog.fechaevaluacion);;
                cmd.Parameters.AddWithValue("@idModulo", prog.IdModulo.ToString());
                cmd.Parameters.AddWithValue("@estado", (object)prog.estado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@supervisor", (object)prog.Supervisor ?? DBNull.Value);

                cn.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }
        
    }
}
