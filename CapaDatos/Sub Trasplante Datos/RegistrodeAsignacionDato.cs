using CapaEntidad.Sub_Trasplante_Entidad;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.Sub_Trasplante_Datos
{
    public class RegistrodeAsignacionDato
    {
        private static readonly RegistrodeAsignacionDato _instancia =
            new RegistrodeAsignacionDato();

        public static RegistrodeAsignacionDato Instancia => _instancia;

        // LISTAR ORDENES DE TRASPLANTE
        public List<KeyValuePair<int, string>> ListarOrdenesTrasplante()
        {
            List<KeyValuePair<int, string>> lista =
                new List<KeyValuePair<int, string>>();

            const string sql = @"
                SELECT registtrasplanteid AS idtrasplante, codigotrasplante
                FROM registtrasplante
                WHERE activo = 'Activo'
                ORDER BY registtrasplanteid DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["idtrasplante"]),
                            dr["codigotrasplante"]?.ToString() ?? string.Empty
                        ));
                    }
                }
            }

            return lista;
        }

        // OBTENER ZONA / MODULO DE LA ORDEN SELECCIONADA
        public string ObtenerZonaOrden(int idTrasplante)
        {
            const string sql = @"
                SELECT idmodulo
                FROM registtrasplante
                WHERE registtrasplanteid = @idtrasplante;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", idTrasplante.ToString());
                cn.Open();

                object resultado = cmd.ExecuteScalar();
                return resultado == null || resultado == DBNull.Value
                    ? string.Empty
                    : $"Módulo {resultado}";
            }
        }

        // LISTAR TRABAJADORES DISPONIBLES
        public List<MantenerTrabajadores> ListarTrabajadoresDisponibles()
        {
            List<MantenerTrabajadores> lista =
                new List<MantenerTrabajadores>();

            const string sql = @"
                SELECT
                    mantenertrabajadoresid AS idtrabajador,
                    codigotrabajador,
                    nombrecompleto,
                    cargo,
                    estado
                FROM mantenertrabajadores
                WHERE estado = 'Activo'
                ORDER BY nombrecompleto ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new MantenerTrabajadores
                        {
                            idTrabajador = dr["idtrabajador"] != DBNull.Value
                                ? Convert.ToInt32(dr["idtrabajador"])
                                : 0,
                            codigoTrabajador = dr["codigotrabajador"]?.ToString() ?? string.Empty,
                            nombreCompleto = dr["nombrecompleto"]?.ToString() ?? string.Empty,
                            cargo = dr["cargo"]?.ToString() ?? string.Empty,
                            estado = dr["estado"]?.ToString() ?? "Activo"
                        });
                    }
                }
            }

            return lista;
        }

        // LISTAR MAQUINAS DISPONIBLES
        public List<KeyValuePair<int, string>> ListarMaquinasDisponibles()
        {
            List<KeyValuePair<int, string>> lista =
                new List<KeyValuePair<int, string>>();

            const string sql = @"
                SELECT maquinariaid AS idmaquinaria, nombremaquinaria
                FROM maquinaria
                WHERE activo = 'Activo'
                  AND disponibilidad = 'Disponible'
                ORDER BY nombremaquinaria ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["idmaquinaria"]),
                            dr["nombremaquinaria"]?.ToString() ?? string.Empty
                        ));
                    }
                }
            }

            return lista;
        }

        // REGISTRAR ASIGNACION DE RECURSOS
        public bool RegistrarAsignacion(
            RegistrodeAsignacion asignacion,
            IEnumerable<int> idsTrabajadores,
            IEnumerable<int> idsMaquinas)
        {
            if (asignacion == null)
                throw new ArgumentNullException(nameof(asignacion));

            if (asignacion.idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar una orden de trasplante válida.");

            List<int> listaTrabajadores = idsTrabajadores?
                .Where(id => id > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            List<int> listaMaquinas = idsMaquinas?
                .Where(id => id > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            if (listaTrabajadores.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos un trabajador.");

            if (listaMaquinas.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos una máquina.");

            const string sqlAsignacion = @"
                INSERT INTO registrodeasignacion
                (
                    idtrasplante,
                    idtrabajador,
                    registtrasplanteid,
                    mantenertrabajadoresid,
                    fechaasignacion,
                    rolcampo,
                    estado,
                    activo
                )
                VALUES
                (
                    @idtrasplante,
                    @idtrabajador,
                    @registtrasplanteid,
                    @mantenertrabajadoresid,
                    @fechaasignacion,
                    @rolcampo,
                    @estado,
                    @activo
                )
                RETURNING registrodeasignacionid, fechaasignacion;";

            const string sqlMaquina = @"
                INSERT INTO asignacion_maquina
                (
                    registrodeasignacionid,
                    maquinariaid
                )
                VALUES
                (
                    @registrodeasignacionid,
                    @maquinariaid
                );";

            DateTime fecha = asignacion.fechaAsignacion == default(DateTime)
                ? DateTime.Now
                : asignacion.fechaAsignacion;

            string estado = string.IsNullOrWhiteSpace(asignacion.estado)
                ? "Asignado"
                : asignacion.estado;

            string activo = string.IsNullOrWhiteSpace(asignacion.activo)
                ? "Activo"
                : asignacion.activo;

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();

                using (NpgsqlTransaction transaccion = cn.BeginTransaction())
                {
                    try
                    {
                        var idsAsignaciones = new List<int>();

                        foreach (int idTrabajador in listaTrabajadores)
                        {
                            using (NpgsqlCommand cmd =
                                new NpgsqlCommand(sqlAsignacion, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@idtrasplante", asignacion.idTrasplante.ToString());
                                cmd.Parameters.AddWithValue("@idtrabajador", idTrabajador.ToString());
                                cmd.Parameters.AddWithValue("@registtrasplanteid", asignacion.idTrasplante.ToString());
                                cmd.Parameters.AddWithValue("@mantenertrabajadoresid", idTrabajador.ToString());
                                cmd.Parameters.AddWithValue("@fechaasignacion", fecha);
                                cmd.Parameters.AddWithValue("@rolcampo",
                                    (object)asignacion.rolCampo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@estado", estado);
                                cmd.Parameters.AddWithValue("@activo", activo);

                                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception("No se pudo registrar la asignación.");

                                    int idAsignacion = Convert.ToInt32(dr["registrodeasignacionid"]);
                                    idsAsignaciones.Add(idAsignacion);

                                    if (idsAsignaciones.Count == 1)
                                    {
                                        asignacion.idAsignacion = idAsignacion;
                                        asignacion.fechaAsignacion = Convert.ToDateTime(dr["fechaasignacion"]);
                                    }
                                }
                            }
                        }

                        foreach (int idAsignacion in idsAsignaciones)
                        {
                            foreach (int idMaquina in listaMaquinas)
                            {
                                using (NpgsqlCommand cmd =
                                    new NpgsqlCommand(sqlMaquina, cn, transaccion))
                                {
                                    cmd.Parameters.AddWithValue("@registrodeasignacionid", idAsignacion.ToString());
                                    cmd.Parameters.AddWithValue("@maquinariaid", idMaquina.ToString());
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaccion.Commit();
                        return true;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
    

