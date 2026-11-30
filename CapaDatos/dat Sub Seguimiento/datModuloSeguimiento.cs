using CapaEntidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datModuloSeguimiento
    {
        private static readonly datModuloSeguimiento _instancia = new datModuloSeguimiento();

        public static datModuloSeguimiento Instancia
        {
            get { return _instancia; }
        }



        public List<Modulo> ListarModulos()
        {
            List<Modulo> lista = new List<Modulo>();
            const string sql = @"
                SELECT moduloid AS idmodulo, codigo, nombremodulo AS nombre, zonaagricola, activo AS estado
                FROM modulo
                ORDER BY moduloid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Modulo mod = new Modulo
                        {
                            idModulo = Convert.ToInt32(dr["idmodulo"]),
                            Codigo = dr["codigo"]?.ToString() ?? string.Empty,
                            NombreModulo = dr["nombre"]?.ToString() ?? string.Empty,
                            ZonaAgricola = dr["zonaagricola"]?.ToString() ?? string.Empty,
                            activo = dr["estado"]?.ToString() ?? string.Empty
                        };
                        lista.Add(mod);
                    }
                }
            }
            return lista;
        }

        public List<Modulo> BuscarModuloPorCodigo(string codigo)
        {
            List<Modulo> lista = new List<Modulo>();
            const string sql = @"
                SELECT moduloid AS idmodulo, codigo, nombremodulo AS nombre, zonaagricola, activo AS estado
                FROM modulo
                WHERE codigo ILIKE @codigo
                ORDER BY moduloid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", "%" + codigo + "%");

                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Modulo mod = new Modulo
                        {
                            idModulo = Convert.ToInt32(dr["idmodulo"]),
                            Codigo = dr["codigo"]?.ToString() ?? string.Empty,
                            NombreModulo = dr["nombre"]?.ToString() ?? string.Empty,
                            ZonaAgricola = dr["zonaagricola"]?.ToString() ?? string.Empty,
                            activo = dr["estado"]?.ToString() ?? string.Empty
                        };
                        lista.Add(mod);
                    }
                }
            }
            return lista;
        }
        public bool InsertarModulo(Modulo mod)
        {
            const string sql = @"
                INSERT INTO modulo (codigo, nombremodulo, zonaagricola, activo)
                VALUES (@codigo, @nombre, @zonaAgricola, @estado);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", mod.Codigo);
                cmd.Parameters.AddWithValue("@nombre", mod.NombreModulo);
                cmd.Parameters.AddWithValue("@zonaAgricola", mod.ZonaAgricola);
                cmd.Parameters.AddWithValue("@estado", mod.activo);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EditarModulo(Modulo mod)
        {
            const string sql = @"
                UPDATE modulo
                SET codigo = @codigo,
                    nombremodulo = @nombre,
                    zonaagricola = @zonaAgricola,
                    activo = @estado
                WHERE moduloid = @idModulo;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idModulo", mod.idModulo.ToString());
                cmd.Parameters.AddWithValue("@codigo", mod.Codigo);
                cmd.Parameters.AddWithValue("@nombre", mod.NombreModulo);
                cmd.Parameters.AddWithValue("@zonaAgricola", mod.ZonaAgricola);
                cmd.Parameters.AddWithValue("@estado", mod.activo);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool InhabilitarModulo(int idModulo)
        {
            const string sql = @"
                UPDATE modulo
                SET activo = 'Inactivo'
                WHERE moduloid = @idModulo;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idModulo", idModulo.ToString());

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
