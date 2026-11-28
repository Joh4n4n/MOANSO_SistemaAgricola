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

        public static RegistrodeAsignacionDato Instancia
        {
            get { return _instancia; }
        }

        // LISTAR ORDENES DE TRASPLANTE
        public List<KeyValuePair<int, string>> ListarOrdenesTrasplante()
        {
            List<KeyValuePair<int, string>> lista =
                new List<KeyValuePair<int, string>>();

            const string sql = @"
                SELECT idorden_trasplante, codigo_orden
                FROM orden_trasplante
                ORDER BY idorden_trasplante DESC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["idorden_trasplante"]),
                            dr["codigo_orden"].ToString()
                        ));
                    }
                }
            }

            return lista;
        }

        // OBTENER ZONA DE LA ORDEN SELECCIONADA
        public string ObtenerZonaOrden(int idOrdenTrasplante)
        {
            const string sql = @"
                SELECT zona_trasplante
                FROM orden_trasplante
                WHERE idorden_trasplante = @idOrden;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idOrden", idOrdenTrasplante);

                cn.Open();

                object resultado = cmd.ExecuteScalar();

                return resultado == null || resultado == DBNull.Value
                    ? string.Empty
                    : resultado.ToString();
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
                    nombres,
                    apellidos,
                    documentoidentidad,
                    rol,
                    estado,
                    fecharegistro,
                    fechainhabilitacion
                FROM trabajador
                WHERE estado = TRUE
                  AND LOWER(rol) IN (
                      'operador de campo',
                      'operador de maquinaria'
                  )
                ORDER BY nombres ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        MantenerTrabajadores trabajador =
                            new MantenerTrabajadores
                            {
                                IdTrabajador = Convert.ToInt32(
                                    dr["idtrabajador"]),

                                CodigoTrabajador =
                                    dr["codigotrabajador"].ToString(),

                                Nombres =
                                    dr["nombres"].ToString(),

                                Apellidos =
                                    dr["apellidos"].ToString(),

                                DocumentoIdentidad =
                                    dr["documentoidentidad"].ToString(),

                                Rol =
                                    dr["rol"].ToString(),

                                Estado =
                                    Convert.ToBoolean(dr["estado"]),

                                FechaRegistro =
                                    Convert.ToDateTime(dr["fecharegistro"]),

                                FechaInhabilitacion =
                                    dr["fechainhabilitacion"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        dr["fechainhabilitacion"])
                            };

                        lista.Add(trabajador);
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
                SELECT idmaquina, nombre_maquina
                FROM maquina
                WHERE estado = TRUE
                ORDER BY nombre_maquina ASC;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["idmaquina"]),
                            dr["nombre_maquina"].ToString()
                        ));
                    }
                }
            }

            return lista;
        }

        // REGISTRAR ASIGNACION DE RECURSOS
        public bool RegistrarAsignacion(RegistrodeAsignacion asignacion)
        {
            if (asignacion == null)
                throw new ArgumentNullException(nameof(asignacion));

            if (asignacion.IdOrdenTrasplante <= 0 ||
                asignacion.IdResponsableCampo <= 0)
                throw new ArgumentException(
                    "Debe seleccionar una orden y un responsable.");

            if (asignacion.IdTrabajadores == null ||
                asignacion.IdTrabajadores.Count == 0)
                throw new ArgumentException(
                    "Debe seleccionar al menos un trabajador.");

            if (asignacion.IdMaquinas == null ||
                asignacion.IdMaquinas.Count == 0)
                throw new ArgumentException(
                    "Debe seleccionar al menos una máquina.");

            if (asignacion.IdTrabajadores.Any(x => x <= 0) ||
                asignacion.IdMaquinas.Any(x => x <= 0))
                throw new ArgumentException(
                    "Los identificadores de trabajadores y máquinas deben ser válidos.");

            const string sqlAsignacion = @"
                INSERT INTO asignacion_recursos
                (
                    idorden_trasplante,
                    idresponsablecampo,
                    fechaasignacion,
                    estadoasignacion
                )
                VALUES
                (
                    @idOrden,
                    @idResponsable,
                    CURRENT_TIMESTAMP,
                    @estado
                )
                RETURNING idasignacion, fechaasignacion;";

            const string sqlTrabajador = @"
                INSERT INTO asignacion_trabajador
                (
                    idasignacion,
                    idtrabajador
                )
                VALUES
                (
                    @idAsignacion,
                    @idTrabajador
                );";

            const string sqlMaquina = @"
                INSERT INTO asignacion_maquina
                (
                    idasignacion,
                    idmaquina
                )
                VALUES
                (
                    @idAsignacion,
                    @idMaquina
                );";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            {
                cn.Open();

                using (NpgsqlTransaction transaccion = cn.BeginTransaction())
                {
                    try
                    {
                        // REGISTRAR ASIGNACION PRINCIPAL
                        using (NpgsqlCommand cmd =
                            new NpgsqlCommand(sqlAsignacion, cn, transaccion))
                        {
                            cmd.Parameters.AddWithValue(
                                "@idOrden", asignacion.IdOrdenTrasplante);

                            cmd.Parameters.AddWithValue(
                                "@idResponsable", asignacion.IdResponsableCampo);

                            string estado = string.IsNullOrWhiteSpace(
                                asignacion.EstadoAsignacion)
                                ? "Registrada"
                                : asignacion.EstadoAsignacion;

                            cmd.Parameters.AddWithValue("@estado", estado);

                            using (NpgsqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                    throw new Exception(
                                        "No se pudo registrar la asignación.");

                                asignacion.IdAsignacion =
                                    Convert.ToInt32(dr["idasignacion"]);

                                asignacion.FechaAsignacion =
                                    Convert.ToDateTime(dr["fechaasignacion"]);
                            }
                        }

                        // REGISTRAR TRABAJADORES ASIGNADOS
                        foreach (int idTrabajador in
                            asignacion.IdTrabajadores.Distinct())
                        {
                            using (NpgsqlCommand cmd =
                                new NpgsqlCommand(sqlTrabajador, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@idAsignacion", asignacion.IdAsignacion);

                                cmd.Parameters.AddWithValue(
                                    "@idTrabajador", idTrabajador);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // REGISTRAR MAQUINAS ASIGNADAS
                        foreach (int idMaquina in
                            asignacion.IdMaquinas.Distinct())
                        {
                            using (NpgsqlCommand cmd =
                                new NpgsqlCommand(sqlMaquina, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@idAsignacion", asignacion.IdAsignacion);

                                cmd.Parameters.AddWithValue(
                                    "@idMaquina", idMaquina);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // CONFIRMAR TRANSACCION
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
    

