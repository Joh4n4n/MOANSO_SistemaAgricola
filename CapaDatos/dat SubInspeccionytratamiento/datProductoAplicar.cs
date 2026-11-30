using CapaEntidad.SubinspeccionyTratamiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_SubInspeccionytratamiento
{
    public class datProductoAplicar
    {
        private static readonly datProductoAplicar _instancia = new datProductoAplicar();
        public static datProductoAplicar Instancia => _instancia;

        public List<ProductoAplicar> ListarProductos()
        {
            List<ProductoAplicar> lista = new List<ProductoAplicar>();

            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"SELECT productoaplicarid, codigoproducto, nombreproducto, principioactivo,
                                      unidadmedida, stockdisponible, activo
                               FROM productoaplicar
                               ORDER BY productoaplicarid DESC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cn.Open();
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ProductoAplicar
                            {
                                idProducto = dr["productoaplicarid"] != DBNull.Value ? Convert.ToInt32(dr["productoaplicarid"]) : 0,
                                codigoProducto = dr["codigoproducto"]?.ToString() ?? string.Empty,
                                nombreProducto = dr["nombreproducto"]?.ToString() ?? string.Empty,
                                principioActivo = dr["principioactivo"]?.ToString() ?? string.Empty,
                                unidadMedida = dr["unidadmedida"]?.ToString() ?? string.Empty,
                                stockDisponible = dr["stockdisponible"] != DBNull.Value ? Convert.ToDecimal(dr["stockdisponible"]) : 0m,
                                activo = dr["activo"]?.ToString() ?? "Activo"
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool InsertarProducto(ProductoAplicar obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"INSERT INTO productoaplicar
                               (codigoproducto, nombreproducto, principioactivo, unidadmedida, stockdisponible, activo)
                               VALUES
                               (@codigoproducto, @nombreproducto, @principioactivo, @unidadmedida, @stockdisponible, @activo);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigoproducto", (object)obj.codigoProducto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreproducto", (object)obj.nombreProducto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@principioactivo", (object)obj.principioActivo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unidadmedida", (object)obj.unidadMedida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stockdisponible", obj.stockDisponible);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EditarProducto(ProductoAplicar obj)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE productoaplicar
                               SET codigoproducto = @codigoproducto,
                                   nombreproducto = @nombreproducto,
                                   principioactivo = @principioactivo,
                                   unidadmedida = @unidadmedida,
                                   stockdisponible = @stockdisponible,
                                   activo = @activo
                               WHERE productoaplicarid = @productoaplicarid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@productoaplicarid", obj.idProducto.ToString());
                    cmd.Parameters.AddWithValue("@codigoproducto", (object)obj.codigoProducto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreproducto", (object)obj.nombreProducto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@principioactivo", (object)obj.principioActivo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unidadmedida", (object)obj.unidadMedida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stockdisponible", obj.stockDisponible);
                    cmd.Parameters.AddWithValue("@activo", (object)obj.activo ?? "Activo");

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool InhabilitarProducto(int idProducto)
        {
            using (NpgsqlConnection cn = global::CapaDatos.Conexion.Instancia.Conectar())
            {
                string sql = @"UPDATE productoaplicar
                               SET activo = 'Inactivo'
                               WHERE productoaplicarid = @productoaplicarid;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@productoaplicarid", idProducto.ToString());

                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
