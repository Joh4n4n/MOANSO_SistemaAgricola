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

        public List<SolicitudRecurso> ListarSolicitudes()
        {
            List<SolicitudRecurso> lista = new List<SolicitudRecurso>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT solicitudrecursoid, codigosolicitud, fechasolicitud, prioridad,
                                      estadosolicitud, observaciones, activo
                               FROM solicitudrecurso
                               ORDER BY solicitudrecursoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new SolicitudRecurso
                            {
                                idSolicitud = dr["solicitudrecursoid"] != DBNull.Value ? Convert.ToInt32(dr["solicitudrecursoid"]) : 0,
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                cn.Open();
                using (NpgsqlTransaction tx = cn.BeginTransaction())
                {
                    string sql = @"INSERT INTO solicitudrecurso
                               (codigosolicitud, fechasolicitud, prioridad, estadosolicitud, observaciones, activo)
                               VALUES
                               (@codigosolicitud, @fechasolicitud, @prioridad, @estadosolicitud, @observaciones, @activo)
                               RETURNING solicitudrecursoid;";

                    int idSolicitud;
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@codigosolicitud", (object)obj.codigoSolicitud ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@fechasolicitud", obj.fechaSolicitud);
                        cmd.Parameters.AddWithValue("@prioridad", (object)obj.prioridad ?? "Media");
                        cmd.Parameters.AddWithValue("@estadosolicitud", (object)obj.estadoSolicitud ?? "Pendiente");
                        cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");
                        idSolicitud = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    const string sqlDetalle = @"INSERT INTO solicitudrecurso_detalle
                        (solicitudrecursoid, tiporecurso, idrecurso, codigo, nombre, cantidad)
                        VALUES (@solicitud, @tipo, @idrecurso, @codigo, @nombre, @cantidad);";
                    foreach (SolicitudRecursoDetalle recurso in obj.recursos)
                    {
                        using (NpgsqlCommand cmd = new NpgsqlCommand(sqlDetalle, cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@solicitud", idSolicitud.ToString());
                            cmd.Parameters.AddWithValue("@tipo", recurso.tipoRecurso);
                            cmd.Parameters.AddWithValue("@idrecurso", recurso.idRecurso.ToString());
                            cmd.Parameters.AddWithValue("@codigo", (object)recurso.codigo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@nombre", (object)recurso.nombre ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@cantidad", recurso.cantidad);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return true;
                }
            }
        }
    }
}
