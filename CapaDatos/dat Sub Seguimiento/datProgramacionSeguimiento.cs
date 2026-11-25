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
            SELECT idprogramacion, fechainicio, fechafin, idmodulo, estado
            FROM programacion
            ORDER BY idprogramacion;";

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
                            fechaInicio = Convert.ToDateTime(dr["fechainicio"]),
                            fechafin = Convert.ToDateTime(dr["fechafin"]),
                            IdModulo = Convert.ToInt32(dr["idmodulo"]),
                            estado = dr["estado"]?.ToString() ?? string.Empty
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
            INSERT INTO programacion (fechainicio, fechafin, idmodulo, estado)
            VALUES (@fechaInicio, @fechaFin, @idModulo, @estado);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@fechaInicio", prog.fechaInicio);
                cmd.Parameters.AddWithValue("@fechaFin", prog.fechafin);
                cmd.Parameters.AddWithValue("@idModulo", prog.IdModulo);
                cmd.Parameters.AddWithValue("@estado", (object)prog.estado ?? DBNull.Value);

                cn.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }
        
    }
}
