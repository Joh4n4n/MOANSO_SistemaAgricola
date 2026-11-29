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
                SELECT idtrasplante, codigotrasplante
                FROM trasplante
                WHERE activo = 'Activo'
                ORDER BY idtrasplante DESC;";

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
                FROM trasplante
                WHERE idtrasplante = @idtrasplante;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", idTrasplante);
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
                    idtrabajador,
                    codigotrabajador,
                    nombrecompleto,
                    cargo,
                    estado
                FROM trabajador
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
                SELECT idmaquinaria, nombremaquinaria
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
                INSERT INTO asignaciontrasplante
                (
                    idtrasplante,
                    idtrabajador,
                    fechaasignacion,
                    rolcampo,
                    estado,
                    activo
                )
                VALUES
                (
                    @idtrasplante,
                    @idtrabajador,
                    @fechaasignacion,
                    @rolcampo,
                    @estado,
                    @activo
                )
                RETURNING idasignacion, fechaasignacion;";

            const string sqlMaquina = @"
                INSERT INTO asignacion_maquina
                (
                    idasignacion,
                    idmaquinaria
                )
                VALUES
                (
                    @idasignacion,
                    @idmaquinaria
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
                        int idAsignacionPrincipal = 0;

                        foreach (int idTrabajador in listaTrabajadores)
                        {
                            using (NpgsqlCommand cmd =
                                new NpgsqlCommand(sqlAsignacion, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@idtrasplante", asignacion.idTrasplante);
                                cmd.Parameters.AddWithValue("@idtrabajador", idTrabajador);
                                cmd.Parameters.AddWithValue("@fechaasignacion", fecha);
                                cmd.Parameters.AddWithValue("@rolcampo",
                                    (object)asignacion.rolCampo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@estado", estado);
                                cmd.Parameters.AddWithValue("@activo", activo);

                                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                                {
                                    if (!dr.Read())
                                        throw new Exception("No se pudo registrar la asignación.");

                                    if (idAsignacionPrincipal == 0)
                                    {
                                        idAsignacionPrincipal = Convert.ToInt32(dr["idasignacion"]);
                                        asignacion.idAsignacion = idAsignacionPrincipal;
                                        asignacion.fechaAsignacion = Convert.ToDateTime(dr["fechaasignacion"]);
                                    }
                                }
                            }
                        }

                        foreach (int idMaquina in listaMaquinas)
                        {
                            using (NpgsqlCommand cmd =
                                new NpgsqlCommand(sqlMaquina, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@idasignacion", idAsignacionPrincipal);
                                cmd.Parameters.AddWithValue("@idmaquinaria", idMaquina);
                                cmd.ExecuteNonQuery();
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
    

