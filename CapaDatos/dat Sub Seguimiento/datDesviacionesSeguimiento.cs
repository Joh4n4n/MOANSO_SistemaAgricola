using CapaEntidad.Sub_Seguimiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datDesviacionesSeguimiento
    {

        private static readonly datDesviacionesSeguimiento _instancia = new datDesviacionesSeguimiento();
        public static datDesviacionesSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<Desviacion> ListarDesviaciones()
        {
            List<Desviacion> lista = new List<Desviacion>();
            const string sql = @"
                SELECT iddesviacion, idtipoincidencia,idevaluacion, fecha, descripcion
                FROM desviacion
                ORDER BY fecha DESC, iddesviacion DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Desviacion desv = new Desviacion
                        {
                            IdDesviacion = Convert.ToInt32(dr["iddesviacion"]),
                            IdTipoIncidencia = Convert.ToInt32(dr["idtipoincidencia"]),
                            IdEvaluacion = Convert.ToInt32(dr["idevaluacion"]),
                            fecRegistro = Convert.ToDateTime(dr["fecha"]),
                            Descripcion = dr["descripcion"]?.ToString() ?? string.Empty
                        };
                        lista.Add(desv);
                    }
                }
            }
            return lista;
        }

        public List<Desviacion> ListarDesviacionesPorTipo(int idTipoIncidencia)
        {
            List<Desviacion> lista = new List<Desviacion>();
            const string sql = @"
                SELECT iddesviacion, idtipoincidencia,idevaluacion, fecha, descripcion
                FROM desviacion
                WHERE idtipoincidencia = @idTipoIncidencia
                ORDER BY fecha DESC, iddesviacion DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idTipoIncidencia", idTipoIncidencia);

                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Desviacion desv = new Desviacion
                        {
                            IdDesviacion = Convert.ToInt32(dr["iddesviacion"]),
                            IdTipoIncidencia = Convert.ToInt32(dr["idtipoincidencia"]),
                            IdEvaluacion = Convert.ToInt32(dr["idevaluacion"]),
                            fecRegistro = Convert.ToDateTime(dr["fecha"]),
                            Descripcion = dr["descripcion"]?.ToString() ?? string.Empty
                        };
                        lista.Add(desv);
                    }
                }
            }
            return lista;
        }

        public bool InsertarDesviacion(Desviacion desv)
        {
            const string sql = @"
                INSERT INTO desviacion (idtipoincidencia,idevaluacion, fecha, descripcion)
                VALUES (@idTipoIncidencia,@idevaluacion, @fecha, @descripcion);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idTipoIncidencia", desv.IdTipoIncidencia);
                cmd.Parameters.AddWithValue("@idevaluacion", desv.IdEvaluacion);
                cmd.Parameters.AddWithValue("@fecha", desv.fecRegistro);
                cmd.Parameters.AddWithValue("@descripcion", (object)desv.Descripcion ?? DBNull.Value);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
