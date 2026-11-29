using CapaEntidad.Sub_Trasplante_Entidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.Sub_Trasplante_Datos
{
    public class RegistTrasplanteDato
    {
        private static readonly RegistTrasplanteDato _instancia =
            new RegistTrasplanteDato();

        public static RegistTrasplanteDato Instancia
        {
            get { return _instancia; }
        }

        // LISTAR ASIGNACIONES PENDIENTES DEL OPERADOR
        public List<RegistTrasplante> ListarAsignacionesPendientes(
            int idOperadorMaquinaria)
        {
            List<RegistTrasplante> lista =
                new List<RegistTrasplante>();

            const string sql = @"
                SELECT
                    ar.idasignacion,
                    ar.idorden_trasplante,
                    ot.codigo_orden,
                    ot.zona_trasplante,
                    tr.idtrabajador AS idoperadormaquinaria,
                    CONCAT_WS(' ', tr.nombres, tr.apellidos)
                        AS nombreoperador,
                    COALESCE(
                        STRING_AGG(DISTINCT m.nombre_maquina, ', '),
                        ''
                    ) AS maquinasasignadas,
                    ar.fechaasignacion
                FROM asignacion_recursos ar

                INNER JOIN orden_trasplante ot
                    ON ar.idorden_trasplante =
                       ot.idorden_trasplante

                INNER JOIN asignacion_trabajador at
                    ON ar.idasignacion = at.idasignacion

                INNER JOIN trabajador tr
                    ON at.idtrabajador = tr.idtrabajador

                LEFT JOIN asignacion_maquina am
                    ON ar.idasignacion = am.idasignacion

                LEFT JOIN maquina m
                    ON am.idmaquina = m.idmaquina

                WHERE tr.idtrabajador = @idOperador
                  AND tr.estado = TRUE
                  AND LOWER(tr.rol) = 'operador de maquinaria'
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM trasplante t
                      WHERE t.idasignacion = ar.idasignacion
                  )

                GROUP BY
                    ar.idasignacion,
                    ar.idorden_trasplante,
                    ot.codigo_orden,
                    ot.zona_trasplante,
                    tr.idtrabajador,
                    tr.nombres,
                    tr.apellidos,
                    ar.fechaasignacion

                ORDER BY ar.fechaasignacion DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idOperador", idOperadorMaquinaria);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        RegistTrasplante trasplante =
                            new RegistTrasplante
                            {
                                IdAsignacion = Convert.ToInt32(
                                    dr["idasignacion"]),

                                IdOrdenTrasplante = Convert.ToInt32(
                                    dr["idorden_trasplante"]),

                                CodigoOrden =
                                    dr["codigo_orden"].ToString(),

                                ZonaTrasplante =
                                    dr["zona_trasplante"].ToString(),

                                IdOperadorMaquinaria = Convert.ToInt32(
                                    dr["idoperadormaquinaria"]),

                                NombreOperador =
                                    dr["nombreoperador"].ToString(),

                                MaquinasAsignadas =
                                    dr["maquinasasignadas"].ToString()
                            };

                        lista.Add(trasplante);
                    }
                }
            }

            return lista;
        }

        // OBTENER UNA ASIGNACION POR SU ID
        public RegistTrasplante ObtenerAsignacionPorId(
            int idAsignacion, int idOperadorMaquinaria)
        {
            const string sql = @"
                SELECT
                    ar.idasignacion,
                    ar.idorden_trasplante,
                    ot.codigo_orden,
                    ot.zona_trasplante,
                    tr.idtrabajador AS idoperadormaquinaria,
                    CONCAT_WS(' ', tr.nombres, tr.apellidos)
                        AS nombreoperador,
                    COALESCE(
                        STRING_AGG(DISTINCT m.nombre_maquina, ', '),
                        ''
                    ) AS maquinasasignadas
                FROM asignacion_recursos ar

                INNER JOIN orden_trasplante ot
                    ON ar.idorden_trasplante =
                       ot.idorden_trasplante

                INNER JOIN asignacion_trabajador at
                    ON ar.idasignacion = at.idasignacion

                INNER JOIN trabajador tr
                    ON at.idtrabajador = tr.idtrabajador

                LEFT JOIN asignacion_maquina am
                    ON ar.idasignacion = am.idasignacion

                LEFT JOIN maquina m
                    ON am.idmaquina = m.idmaquina

                WHERE ar.idasignacion = @idAsignacion
                  AND tr.idtrabajador = @idOperador
                  AND tr.estado = TRUE
                  AND LOWER(tr.rol) = 'operador de maquinaria'

                GROUP BY
                    ar.idasignacion,
                    ar.idorden_trasplante,
                    ot.codigo_orden,
                    ot.zona_trasplante,
                    tr.idtrabajador,
                    tr.nombres,
                    tr.apellidos;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idAsignacion", idAsignacion);

                cmd.Parameters.AddWithValue(
                    "@idOperador", idOperadorMaquinaria);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new RegistTrasplante
                        {
                            IdAsignacion = Convert.ToInt32(
                                dr["idasignacion"]),

                            IdOrdenTrasplante = Convert.ToInt32(
                                dr["idorden_trasplante"]),

                            CodigoOrden =
                                dr["codigo_orden"].ToString(),

                            ZonaTrasplante =
                                dr["zona_trasplante"].ToString(),

                            IdOperadorMaquinaria = Convert.ToInt32(
                                dr["idoperadormaquinaria"]),

                            NombreOperador =
                                dr["nombreoperador"].ToString(),

                            MaquinasAsignadas =
                                dr["maquinasasignadas"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        // INSERTAR TRASPLANTE
        public bool InsertarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));

            if (trasplante.IdAsignacion <= 0 ||
                trasplante.IdOperadorMaquinaria <= 0)
                throw new ArgumentException(
                    "Debe seleccionar una asignación y un operador válido.");

            if (trasplante.CantidadPlantasTrasplantadas <= 0)
                throw new ArgumentException(
                    "La cantidad de plantas debe ser mayor que cero.");

            const string sql = @"
                INSERT INTO trasplante
                (
                    idasignacion,
                    idoperadormaquinaria,
                    fechaejecucion,
                    cantidadplantastrasplantadas,
                    fechafinalizacion,
                    estadotrasplante,
                    observaciones
                )
                SELECT
                    @idAsignacion,
                    @idOperador,
                    @fecha,
                    @cantidad,
                    NULL,
                    'En ejecución',
                    @observaciones

                WHERE EXISTS
                (
                    SELECT 1
                    FROM asignacion_trabajador at
                    INNER JOIN trabajador tr
                        ON at.idtrabajador = tr.idtrabajador
                    WHERE at.idasignacion = @idAsignacion
                      AND at.idtrabajador = @idOperador
                      AND tr.estado = TRUE
                      AND LOWER(tr.rol) = 'operador de maquinaria'
                )

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM trasplante t
                    WHERE t.idasignacion = @idAsignacion
                )

                RETURNING idtrasplante, estadotrasplante;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue(
                    "@idAsignacion", trasplante.IdAsignacion);

                cmd.Parameters.AddWithValue(
                    "@idOperador", trasplante.IdOperadorMaquinaria);

                cmd.Parameters.AddWithValue(
                    "@fecha", trasplante.FechaEjecucion);

                cmd.Parameters.AddWithValue(
                    "@cantidad",
                    trasplante.CantidadPlantasTrasplantadas);

                cmd.Parameters.AddWithValue(
                    "@observaciones",
                    (object)trasplante.Observaciones ?? DBNull.Value);

                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        trasplante.IdTrasplante =
                            Convert.ToInt32(dr["idtrasplante"]);

                        trasplante.EstadoTrasplante =
                            dr["estadotrasplante"].ToString();

                        return true;
                    }
                }
            }

            return false;
        }

        // REGISTRAR FINALIZACION DEL TRASPLANTE
        public bool RegistrarFinalizacion(int idTrasplante)
        {
            const string sql = @"
                UPDATE trasplante
                SET
                    fechafinalizacion = CURRENT_TIMESTAMP,
                    estadotrasplante = 'Finalizado'
                WHERE idtrasplante = @id
                  AND estadotrasplante = 'En ejecución';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@id", idTrasplante);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
    

