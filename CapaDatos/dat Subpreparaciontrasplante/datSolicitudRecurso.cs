using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datSolicitudRecurso
    {
        private static readonly datSolicitudRecurso _instancia = new datSolicitudRecurso();
        public static datSolicitudRecurso Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<SolicitudRecurso> ListarSolicitudes()
        {
            List<SolicitudRecurso> lista = new List<SolicitudRecurso>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idsolicitud, codigosolicitud, fechasolicitud, prioridad,
                                      estadosolicitud, observaciones, activo
                               FROM solicitudrecurso
                               ORDER BY idsolicitud DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new SolicitudRecurso
                            {
                                idSolicitud = dr["idsolicitud"] != DBNull.Value ? Convert.ToInt32(dr["idsolicitud"]) : 0,
                                codigoSolicitud = dr["codigosolicitud"]?.ToString() ?? string.Empty,
                                fechaSolicitud = dr["fechasolicitud"] != DBNull.Value ? Convert.ToDateTime(dr["fechasolicitud"]) : DateTime.Now,
                                prioridad = dr["prioridad"]?.ToString() ?? "Media",
                                estadoSolicitud = dr["estadosolicitud"]?.ToString() ?? "Pendiente",
                                observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarSolicitud(SolicitudRecurso obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO solicitudrecurso
                               (codigosolicitud, fechasolicitud, prioridad, estadosolicitud, observaciones, activo)
                               VALUES
                               (@codigosolicitud, @fechasolicitud, @prioridad, @estadosolicitud, @observaciones, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigosolicitud", (object)obj.codigoSolicitud ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechasolicitud", obj.fechaSolicitud);
                    cmd.Parameters.AddWithValue("@prioridad", (object)obj.prioridad ?? "Media");
                    cmd.Parameters.AddWithValue("@estadosolicitud", (object)obj.estadoSolicitud ?? "Pendiente");
                    cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
