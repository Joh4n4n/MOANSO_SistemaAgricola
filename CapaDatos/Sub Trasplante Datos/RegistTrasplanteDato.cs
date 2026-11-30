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

        public static RegistTrasplanteDato Instancia => _instancia;

        public List<RegistTrasplante> ListarTrasplantes()
        {
            List<RegistTrasplante> lista = new List<RegistTrasplante>();

            const string sql = @"
                SELECT
                    registtrasplanteid AS idtrasplante,
                    codigotrasplante,
                    idmodulo,
                    fechatrasplante,
                    cantidadplantas,
                    observaciones,
                    estado,
                    activo
                FROM registtrasplante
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
                        lista.Add(new RegistTrasplante
                        {
                            idTrasplante = dr["idtrasplante"] != DBNull.Value
                                ? Convert.ToInt32(dr["idtrasplante"])
                                : 0,
                            codigoTrasplante = dr["codigotrasplante"]?.ToString() ?? string.Empty,
                            idModulo = dr["idmodulo"] != DBNull.Value
                                ? Convert.ToInt32(dr["idmodulo"])
                                : 0,
                            fechaTrasplante = dr["fechatrasplante"] != DBNull.Value
                                ? Convert.ToDateTime(dr["fechatrasplante"])
                                : DateTime.Now,
                            cantidadPlantas = dr["cantidadplantas"] != DBNull.Value
                                ? Convert.ToInt32(dr["cantidadplantas"])
                                : 0,
                            observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                            estado = dr["estado"]?.ToString() ?? "Registrado",
                            activo = dr["activo"]?.ToString() ?? "Activo"
                        });
                    }
                }
            }

            return lista;
        }

        public RegistTrasplante ObtenerPorId(int idTrasplante)
        {
            const string sql = @"
                SELECT
                    registtrasplanteid AS idtrasplante,
                    codigotrasplante,
                    idmodulo,
                    fechatrasplante,
                    cantidadplantas,
                    observaciones,
                    estado,
                    activo
                FROM registtrasplante
                WHERE registtrasplanteid = @idtrasplante;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", idTrasplante.ToString());
                cn.Open();

                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new RegistTrasplante
                        {
                            idTrasplante = dr["idtrasplante"] != DBNull.Value
                                ? Convert.ToInt32(dr["idtrasplante"])
                                : 0,
                            codigoTrasplante = dr["codigotrasplante"]?.ToString() ?? string.Empty,
                            idModulo = dr["idmodulo"] != DBNull.Value
                                ? Convert.ToInt32(dr["idmodulo"])
                                : 0,
                            fechaTrasplante = dr["fechatrasplante"] != DBNull.Value
                                ? Convert.ToDateTime(dr["fechatrasplante"])
                                : DateTime.Now,
                            cantidadPlantas = dr["cantidadplantas"] != DBNull.Value
                                ? Convert.ToInt32(dr["cantidadplantas"])
                                : 0,
                            observaciones = dr["observaciones"]?.ToString() ?? string.Empty,
                            estado = dr["estado"]?.ToString() ?? "Registrado",
                            activo = dr["activo"]?.ToString() ?? "Activo"
                        };
                    }
                }
            }

            return null;
        }

        public bool InsertarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));

            if (trasplante.idModulo <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido.");

            if (trasplante.cantidadPlantas <= 0)
                throw new ArgumentException("La cantidad de plantas debe ser mayor que cero.");

            const string sql = @"
                INSERT INTO registtrasplante
                (
                    codigotrasplante,
                    idmodulo,
                    fechatrasplante,
                    cantidadplantas,
                    observaciones,
                    estado,
                    activo
                )
                VALUES
                (
                    @codigotrasplante,
                    @idmodulo,
                    @fechatrasplante,
                    @cantidadplantas,
                    @observaciones,
                    @estado,
                    @activo
                )
                RETURNING registtrasplanteid;";

            DateTime fecha = trasplante.fechaTrasplante == default(DateTime)
                ? DateTime.Now
                : trasplante.fechaTrasplante;

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigotrasplante",
                    (object)trasplante.codigoTrasplante ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@idmodulo", trasplante.idModulo.ToString());
                cmd.Parameters.AddWithValue("@fechatrasplante", fecha);
                cmd.Parameters.AddWithValue("@cantidadplantas", trasplante.cantidadPlantas);
                cmd.Parameters.AddWithValue("@observaciones",
                    (object)trasplante.observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado",
                    string.IsNullOrWhiteSpace(trasplante.estado) ? "Registrado" : trasplante.estado);
                cmd.Parameters.AddWithValue("@activo",
                    string.IsNullOrWhiteSpace(trasplante.activo) ? "Activo" : trasplante.activo);

                cn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    trasplante.idTrasplante = Convert.ToInt32(result);
                    return true;
                }
            }

            return false;
        }

        public bool ActualizarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));
            if (trasplante.idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            const string sql = @"
                UPDATE registtrasplante
                SET codigotrasplante = @codigotrasplante,
                    idmodulo = @idmodulo,
                    fechatrasplante = @fechatrasplante,
                    cantidadplantas = @cantidadplantas,
                    observaciones = @observaciones,
                    estado = @estado,
                    activo = @activo
                WHERE registtrasplanteid = @idtrasplante
                  AND activo = 'Activo';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", trasplante.idTrasplante.ToString());
                cmd.Parameters.AddWithValue("@codigotrasplante", trasplante.codigoTrasplante);
                cmd.Parameters.AddWithValue("@idmodulo", trasplante.idModulo.ToString());
                cmd.Parameters.AddWithValue("@fechatrasplante", trasplante.fechaTrasplante);
                cmd.Parameters.AddWithValue("@cantidadplantas", trasplante.cantidadPlantas);
                cmd.Parameters.AddWithValue("@observaciones", (object)trasplante.observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", trasplante.estado);
                cmd.Parameters.AddWithValue("@activo", trasplante.activo);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool RegistrarFinalizacion(int idTrasplante)
        {
            const string sql = @"
                UPDATE registtrasplante
                SET estado = 'Finalizado'
                WHERE registtrasplanteid = @idtrasplante
                  AND activo = 'Activo';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrasplante", idTrasplante.ToString());
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
    

