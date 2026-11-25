using CapaEntidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datPlantaSeguimiento
    {

        private static readonly datPlantaSeguimiento _instancia = new datPlantaSeguimiento();

        public static datPlantaSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<Planta> ListarPlantas()
        {
            List<Planta> lista = new List<Planta>();
            const string sql = @"
                SELECT idplanta, codigo, nombrecomun, variedad, estado
                FROM planta
                ORDER BY idplanta DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Planta pl = new Planta
                        {
                            idPlanta = Convert.ToInt32(dr["idplanta"]),
                            codigoPlanta = dr["codigo"]?.ToString() ?? string.Empty,
                            NombreComun = dr["nombrecomun"]?.ToString() ?? string.Empty,
                            Variedad = dr["variedad"]?.ToString() ?? string.Empty,
                            Activo = dr["estado"]?.ToString() ?? string.Empty
                        };
                        lista.Add(pl);
                    }
                }
            }
            return lista;
        }

        public List<Planta> BuscarPlantaPorCodigo(string codigo)
        {
            List<Planta> lista = new List<Planta>();
            const string sql = @"
                SELECT idplanta, codigo, nombrecomun, variedad, estado
                FROM planta
                WHERE codigo ILIKE @codigo
                ORDER BY idplanta DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", "%" + codigo + "%");

                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Planta pl = new Planta
                        {
                            idPlanta = Convert.ToInt32(dr["idplanta"]),
                            codigoPlanta = dr["codigo"]?.ToString() ?? string.Empty,
                            NombreComun = dr["nombrecomun"]?.ToString() ?? string.Empty,
                            Variedad = dr["variedad"]?.ToString() ?? string.Empty,
                            Activo = dr["estado"]?.ToString() ?? string.Empty
                        };
                        lista.Add(pl);
                    }
                }
            }
            return lista;
        }

        public bool InsertarPlanta(Planta pl)
        {
            const string sql = @"
                INSERT INTO planta (codigo, nombrecomun, variedad, estado)
                VALUES (@codigo, @nombreComun, @variedad, @estado);";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", pl.codigoPlanta);
                cmd.Parameters.AddWithValue("@nombreComun", pl.NombreComun);
                cmd.Parameters.AddWithValue("@variedad", pl.Variedad);
                cmd.Parameters.AddWithValue("@estado", pl.Activo);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EditarPlanta(Planta pl)
        {
            const string sql = @"
                UPDATE planta
                SET codigo = @codigo,
                    nombrecomun = @nombreComun,
                    variedad = @variedad,
                    estado = @estado
                WHERE idplanta = @idPlanta;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idPlanta", pl.idPlanta);
                cmd.Parameters.AddWithValue("@codigo", pl.codigoPlanta);
                cmd.Parameters.AddWithValue("@nombreComun", pl.NombreComun);
                cmd.Parameters.AddWithValue("@variedad", pl.Variedad);
                cmd.Parameters.AddWithValue("@estado", pl.Activo);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool InhabilitarPlanta(int idPlanta)
        {
            const string sql = @"
                UPDATE planta
                SET estado = 'Inactivo'
                WHERE idplanta = @idPlanta;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idPlanta", idPlanta);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
