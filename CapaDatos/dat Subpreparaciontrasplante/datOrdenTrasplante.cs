using CapaEntidad.SubPreparacionTrasplante;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Subpreparaciontrasplante
{
    public class datOrdenTrasplante
    {
        private static readonly datOrdenTrasplante _instancia = new datOrdenTrasplante();
        public static datOrdenTrasplante Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<OrdenTrasplante> ListarOrdenes()
        {
            List<OrdenTrasplante> lista = new List<OrdenTrasplante>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idordentrasplante, idsolicitud, idinformeestado, codigoorden,
                                      fechaemision, observaciones, estadoorden, activo
                               FROM ordentrasplante
                               ORDER BY idordentrasplante DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new OrdenTrasplante
                            {
                                idOrdenTrasplante = dr["idordentrasplante"] != DBNull.Value ? Convert.ToInt32(dr["idordentrasplante"]) : 0,
                                idSolicitud = dr["idsolicitud"] != DBNull.Value ? Convert.ToInt32(dr["idsolicitud"]) : 0,
                                idInformeEstado = dr["idinformeestado"] != DBNull.Value ? Convert.ToInt32(dr["idinformeestado"]) : 0,
                                codigoOrden = dr["codigoorden"]?.ToString() ?? string.Empty,
                                fechaEmision = dr["fechaemision"] != DBNull.Value ? Convert.ToDateTime(dr["fechaemision"]) : DateTime.Now,
                                observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                                estadoOrden = dr["estadoorden"]?.ToString() ?? "Emitida",
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarOrden(OrdenTrasplante obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO ordentrasplante
                               (idsolicitud, idinformeestado, codigoorden, fechaemision, observaciones, estadoorden, activo)
                               VALUES
                               (@idsolicitud, @idinformeestado, @codigoorden, @fechaemision, @observaciones, @estadoorden, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idsolicitud", obj.idSolicitud);
                    cmd.Parameters.AddWithValue("@idinformeestado", obj.idInformeEstado);
                    cmd.Parameters.AddWithValue("@codigoorden", (object)obj.codigoOrden ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaemision", obj.fechaEmision);
                    cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@estadoorden", (object)obj.estadoOrden ?? "Emitida");
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
