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
        public List<string> ListarTiposIncidencia()
        {
            List<string> lista = new List<string>();

            const string sql = @"
                SELECT DISTINCT tipoincidencia
                FROM registincidencia
                WHERE activo = 'Activo'
                  AND tipoincidencia IS NOT NULL
                  AND TRIM(tipoincidencia) <> ''
                ORDER BY tipoincidencia ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(dr["tipoincidencia"].ToString());
                    }
                }
            }

            // Permite registrar la primera incidencia cuando la tabla aún no contiene tipos.
            if (lista.Count == 0)
            {
                lista.AddRange(new[]
                {
                    "Falla de maquinaria",
                    "Incidente de seguridad",
                    "Problema de riego",
                    "Plaga o enfermedad",
                    "Otro"
                });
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
        private List<RegistIncidencia> ObtenerIncidencias(int? idTrasplante)
        {
            List<RegistIncidencia> lista = new List<RegistIncidencia>();

            string sql = @"
                SELECT
                    registincidenciaid AS idincidencia,
                    idtrasplante,
                    idtrabajador,
                    fechaincidencia,
                    tipoincidencia,
                    descripcion,
                    gravedad,
                    estado,
                    activo
                FROM registincidencia
                WHERE activo = 'Activo'";

            if (idTrasplante.HasValue)
            {
                sql += " AND idtrasplante = @idtrasplante";
            }

            sql += @"
                ORDER BY fechaincidencia DESC,
                         idincidencia DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                if (idTrasplante.HasValue)
                {
                    cmd.Parameters.AddWithValue("@idtrasplante", idTrasplante.Value.ToString());
                }

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new RegistIncidencia
                        {
                            idIncidencia = dr["idincidencia"] != DBNull.Value
                                ? Convert.ToInt32(dr["idincidencia"])
                                : 0,
                            idTrasplante = dr["idtrasplante"] != DBNull.Value
                                ? Convert.ToInt32(dr["idtrasplante"])
                                : 0,
                            idTrabajador = dr["idtrabajador"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["idtrabajador"]),
                            fechaIncidencia = dr["fechaincidencia"] != DBNull.Value
                                ? Convert.ToDateTime(dr["fechaincidencia"])
                                : DateTime.Now,
                            tipoIncidencia = dr["tipoincidencia"]?.ToString() ?? string.Empty,
                            descripcion = dr["descripcion"]?.ToString() ?? string.Empty,
                            gravedad = dr["gravedad"]?.ToString() ?? "Media",
                            estado = dr["estado"]?.ToString() ?? "Abierta",
                            activo = dr["activo"]?.ToString() ?? "Activo"
                        });
                    }
                }
            }

            return lista;
        }

        // INSERTAR INCIDENCIA
        public bool InsertarIncidencia(RegistIncidencia incidencia)
        {
            if (incidencia == null)
                throw new ArgumentNullException(nameof(incidencia));

            if (incidencia.idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            const string sql = @"
                INSERT INTO registincidencia
                (
                    idtrasplante,
                    idtrabajador,
                    fechaincidencia,
                    tipoincidencia,
                    descripcion,
                    gravedad,
                    estado,
                    activo
                )
                VALUES
                (
                    @idtrasplante,
                    @idtrabajador,
                    @fechaincidencia,
                    @tipoincidencia,
                    @descripcion,
                    @gravedad,
                    @estado,
                    @activo
                )
                RETURNING registincidenciaid AS idincidencia, fechaincidencia, estado;";

            DateTime fecha = incidencia.fechaIncidencia == default(DateTime)
                ? DateTime.Now
                : incidencia.fechaIncidencia;

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", incidencia.idTrasplante.ToString());
                cmd.Parameters.AddWithValue("@idtrabajador",
                    incidencia.idTrabajador.HasValue
                        ? (object)incidencia.idTrabajador.Value.ToString().ToString()
                        : DBNull.Value);
                cmd.Parameters.AddWithValue("@fechaincidencia", fecha);
                cmd.Parameters.AddWithValue("@tipoincidencia",
                    (object)incidencia.tipoIncidencia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@descripcion",
                    (object)incidencia.descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@gravedad",
                    string.IsNullOrWhiteSpace(incidencia.gravedad) ? "Media" : incidencia.gravedad);
                cmd.Parameters.AddWithValue("@estado",
                    string.IsNullOrWhiteSpace(incidencia.estado) ? "Abierta" : incidencia.estado);
                cmd.Parameters.AddWithValue("@activo",
                    string.IsNullOrWhiteSpace(incidencia.activo) ? "Activo" : incidencia.activo);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        incidencia.idIncidencia = Convert.ToInt32(dr["idincidencia"]);
                        incidencia.fechaIncidencia = Convert.ToDateTime(dr["fechaincidencia"]);
                        incidencia.estado = dr["estado"].ToString();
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
                UPDATE registincidencia
                SET estado = 'Enviada a mantenimiento'
                WHERE registincidenciaid = @idincidencia
                  AND activo = 'Activo';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idincidencia", idIncidencia.ToString());
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
    

