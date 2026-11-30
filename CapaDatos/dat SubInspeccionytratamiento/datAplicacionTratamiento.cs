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

        public List<AplicacionTratamiento> ListarAplicaciones()
        {
            List<AplicacionTratamiento> lista = new List<AplicacionTratamiento>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT aplicaciontratamientoid, tratamientoid AS idtratamiento, idproducto, fechaaplicacion,
                                      dosisaplicacion, observacion AS observaciones, estadoaplicacion
                               FROM aplicaciontratamiento
                               ORDER BY aplicaciontratamientoid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AplicacionTratamiento
                            {
                                idAplicacion = dr["aplicaciontratamientoid"] != DBNull.Value ? Convert.ToInt32(dr["aplicaciontratamientoid"]) : 0,
                                idTratamiento = dr["idtratamiento"] != DBNull.Value ? Convert.ToInt32(dr["idtratamiento"]) : 0,
                                idProducto = dr["idproducto"] != DBNull.Value ? Convert.ToInt32(dr["idproducto"]) : 0,
                                fechaAplicacion = dr["fechaaplicacion"] != DBNull.Value ? Convert.ToDateTime(dr["fechaaplicacion"]) : DateTime.Now,
                                dosisAplicada = dr["dosisaplicacion"] != DBNull.Value ? Convert.ToDecimal(dr["dosisaplicacion"]) : 0m,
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
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO aplicaciontratamiento
                               (tratamientoid, idproducto, fechaaplicacion, dosisaplicacion, observacion, estadoaplicacion)
                               VALUES
                               (@idtratamiento, @idproducto, @fechaaplicacion, @dosisaplicacion, @observaciones, @estadoaplicacion);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idtratamiento", obj.idTratamiento.ToString());
                    cmd.Parameters.AddWithValue("@idproducto", obj.idProducto.ToString());
                    cmd.Parameters.AddWithValue("@fechaaplicacion", obj.fechaAplicacion);
                    cmd.Parameters.AddWithValue("@dosisaplicacion", obj.dosisAplicada);
                    cmd.Parameters.AddWithValue("@observaciones", (object)obj.observaciones ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@estadoaplicacion", (object)obj.estadoAplicacion ?? "Registrada");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
