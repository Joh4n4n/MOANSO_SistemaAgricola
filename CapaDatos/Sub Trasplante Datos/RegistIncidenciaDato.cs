using CapaEntidad.Sub_Trasplante_Entidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.Sub_Trasplante_Datos
{
    public class RegistIncidenciaDato
    {
        
        private static readonly RegistIncidenciaDato _instancia =
            new RegistIncidenciaDato();

        public static RegistIncidenciaDato Instancia
        {
            get { return _instancia; }
        }

        // LISTAR TIPOS DE INCIDENCIA
        public List<KeyValuePair<int, string>> ListarTiposIncidencia()
        {
            List<KeyValuePair<int, string>> lista =
                new List<KeyValuePair<int, string>>();

            const string sql = @"
                SELECT idtipoincidencia, nombre
                FROM tipo_incidencia
                WHERE estado = TRUE
                ORDER BY nombre ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["idtipoincidencia"]),
                            dr["nombre"].ToString()
                        ));
                    }
                }
            }

            return lista;
        }

        // LISTAR TODAS LAS INCIDENCIAS
        public List<RegistIncidencia> ListarIncidencias()
        {
            return ObtenerIncidencias(null);
        }

        // LISTAR INCIDENCIAS POR TRASPLANTE
        public List<RegistIncidencia> ListarIncidenciasPorTrasplante(
            int idTrasplante)
        {
            return ObtenerIncidencias(idTrasplante);
        }

        // CONSULTA INTERNA DE INCIDENCIAS
        private List<RegistIncidencia> ObtenerIncidencias(
            int? idTrasplante)
        {
            List<RegistIncidencia> lista =
                new List<RegistIncidencia>();

            string sql = @"
                SELECT
                    i.idincidencia,
                    i.idtrasplante,
                    i.idoperadormaquinaria,
                    i.idtipoincidencia,
                    ti.nombre AS nombretipoincidencia,
                    i.zonatrasplante,
                    i.descripcion,
                    i.fecharegistro,
                    i.estadoincidencia,
                    i.fechaenviomantenimiento
                FROM incidencia i
                INNER JOIN tipo_incidencia ti
                    ON i.idtipoincidencia = ti.idtipoincidencia";

            if (idTrasplante.HasValue)
            {
                sql += " WHERE i.idtrasplante = @idTrasplante";
            }

            sql += @"
                ORDER BY i.fecharegistro DESC,
                         i.idincidencia DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                if (idTrasplante.HasValue)
                {
                    cmd.Parameters.AddWithValue(
                        "@idTrasplante", idTrasplante.Value);
                }

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        RegistIncidencia incidencia =
                            new RegistIncidencia
                            {
                                IdIncidencia = Convert.ToInt32(
                                    dr["idincidencia"]),

                                IdTrasplante = Convert.ToInt32(
                                    dr["idtrasplante"]),

                                IdOperadorMaquinaria = Convert.ToInt32(
                                    dr["idoperadormaquinaria"]),

                                IdTipoIncidencia = Convert.ToInt32(
                                    dr["idtipoincidencia"]),

                                NombreTipoIncidencia =
                                    dr["nombretipoincidencia"].ToString(),

                                ZonaTrasplante =
                                    dr["zonatrasplante"].ToString(),

                                Descripcion =
                                    dr["descripcion"].ToString(),

                                FechaRegistro = Convert.ToDateTime(
                                    dr["fecharegistro"]),

                                EstadoIncidencia =
                                    dr["estadoincidencia"].ToString(),

                                FechaEnvioMantenimiento =
                                    dr["fechaenviomantenimiento"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        dr["fechaenviomantenimiento"])
                            };

                        lista.Add(incidencia);
                    }
                }
            }

            return lista;
        }

        // INSERTAR INCIDENCIA
        public bool InsertarIncidencia(RegistIncidencia incidencia)
        {
            const string sql = @"
                INSERT INTO incidencia
                (
                    idtrasplante,
                    idoperadormaquinaria,
                    idtipoincidencia,
                    zonatrasplante,
                    descripcion,
                    fecharegistro,
                    estadoincidencia
                )
                VALUES
                (
                    @idtrasplante,
                    @idoperador,
                    @idtipo,
                    @zona,
                    @descripcion,
                    CURRENT_TIMESTAMP,
                    'Registrada'
                )
                RETURNING idincidencia, fecharegistro,
                          estadoincidencia;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idtrasplante", incidencia.IdTrasplante);

                cmd.Parameters.AddWithValue(
                    "@idoperador", incidencia.IdOperadorMaquinaria);

                cmd.Parameters.AddWithValue(
                    "@idtipo", incidencia.IdTipoIncidencia);

                cmd.Parameters.AddWithValue(
                    "@zona", incidencia.ZonaTrasplante);

                cmd.Parameters.AddWithValue(
                    "@descripcion", incidencia.Descripcion);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        incidencia.IdIncidencia = Convert.ToInt32(
                            dr["idincidencia"]);

                        incidencia.FechaRegistro = Convert.ToDateTime(
                            dr["fecharegistro"]);

                        incidencia.EstadoIncidencia =
                            dr["estadoincidencia"].ToString();

                        return true;
                    }
                }
            }

            return false;
        }

        // ENVIAR INCIDENCIA A MANTENIMIENTO
        public bool EnviarIncidenciaMantenimiento(int idIncidencia)
        {
            const string sql = @"
                UPDATE incidencia
                SET
                    estadoincidencia = 'Enviada a mantenimiento',
                    fechaenviomantenimiento = CURRENT_TIMESTAMP
                WHERE idincidencia = @id
                  AND estadoincidencia = 'Registrada';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@id", idIncidencia);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
    

