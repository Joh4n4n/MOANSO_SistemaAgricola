using CapaEntidad.Sub_Seguimiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datTipoIncidenciaSeguimiento
    {
        private static readonly datTipoIncidenciaSeguimiento _instancia = new datTipoIncidenciaSeguimiento();

        public static datTipoIncidenciaSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<TipoIncidencia> ListarTiposIncidencia()
        {
            List<TipoIncidencia> lista = new List<TipoIncidencia>();
            const string sql = @"
                SELECT tipoincidenciaid AS idtipoincidencia, nombretipo AS nombre, descripcionincidencia AS descripcion, activotipo AS estado
                FROM tipoincidencia
                ORDER BY nombretipo;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        TipoIncidencia tipo = new TipoIncidencia
                        {
                            IdTipoIncidencia = Convert.ToInt32(dr["idtipoincidencia"]),
                            NombreTipo = dr["nombre"]?.ToString() ?? string.Empty,
                            DescripcionIncidencia = dr["descripcion"]?.ToString() ?? string.Empty,
                            activoTipo = dr["estado"]?.ToString() ?? string.Empty
                        };
                        lista.Add(tipo);
                    }
                }
            }

            return lista;
        }

        public TipoIncidencia BuscarTipoIncidenciaPorId(int idTipoIncidencia)
        {
            TipoIncidencia tipo = null;
            const string sql = @"
                SELECT tipoincidenciaid AS idtipoincidencia, nombretipo AS nombre, descripcionincidencia AS descripcion, activotipo AS estado
                FROM tipoincidencia
                WHERE tipoincidenciaid = @idTipoIncidencia;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idTipoIncidencia", idTipoIncidencia.ToString());

                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        tipo = new TipoIncidencia
                        {
                            IdTipoIncidencia = Convert.ToInt32(dr["idtipoincidencia"]),
                            NombreTipo = dr["nombre"]?.ToString() ?? string.Empty,
                            DescripcionIncidencia = dr["descripcion"]?.ToString() ?? string.Empty,
                            activoTipo = dr["estado"]?.ToString() ?? string.Empty
                        };
                    }
                }
            }

            return tipo;
        }
    }
}
