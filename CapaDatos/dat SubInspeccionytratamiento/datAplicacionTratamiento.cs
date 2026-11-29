using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class datAplicacionTratamiento
    {
        private static readonly datAplicacionTratamiento _instancia = new datAplicacionTratamiento();
        public static datAplicacionTratamiento Instancia => _instancia;

        private string cadenaConexion = "TU_CADENA_CONEXION_SUPABASE_NPGSQL";

        public List<AplicacionTratamiento> ListarAplicaciones()
        {
            List<AplicacionTratamiento> lista = new List<AplicacionTratamiento>();

            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"SELECT idaplicacion, idtratamiento, idproducto, fechaaplicacion,
                                      dosisaplicada, observaciones, estadoaplicacion
                               FROM aplicaciontratamiento
                               ORDER BY idaplicacion DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AplicacionTratamiento
                            {
                                idAplicacion = dr["idaplicacion"] != DBNull.Value ? Convert.ToInt32(dr["idaplicacion"]) : 0,
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                idProducto = dr["idproducto"] != DBNull.Value ? Convert.ToInt32(dr["idproducto"]) : 0,
                                fechaAplicacion = dr["fechaaplicacion"] != DBNull.Value ? Convert.ToDateTime(dr["fechaaplicacion"]) : DateTime.Now,
                                dosisAplicada = dr["dosisaplicada"] != DBNull.Value ? Convert.ToDecimal(dr["dosisaplicada"]) : 0m,
                                observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                                estadoAplicacion = dr["estadoaplicacion"]?.ToString() ?? "Registrada"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarAplicacion(AplicacionTratamiento obj)
        {
            using (NpgsqlConnection cn = new NpgsqlConnection(cadenaConexion))
            {
                string sql = @"INSERT INTO aplicaciontratamiento
                               (idtratamiento, idproducto, fechaaplicacion, dosisaplicada, observaciones, estadoaplicacion)
                               VALUES
                               (@idtratamiento, @idproducto, @fechaaplicacion, @dosisaplicada, @observaciones, @estadoaplicacion);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento);
                    cmd.Parameters.AddWithValue("@idproducto", obj.idProducto);
                    cmd.Parameters.AddWithValue("@fechaaplicacion", obj.fechaAplicacion);
                    cmd.Parameters.AddWithValue("@dosisaplicada", obj.dosisAplicada);
                    cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@estadoaplicacion", (object)obj.estadoAplicacion ?? "Registrada");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
