using CapaEntidad.Sub_Trasplante_Entidad;
using Npgsql;
using System;
using System.Collections.Generic;

namespace CapaDatos.Sub_Trasplante_Datos
{
    public class MantenerTrabajadoresDato
	{
        private static readonly MantenerTrabajadoresDato _instancia =
            new MantenerTrabajadoresDato();

        public static MantenerTrabajadoresDato Instancia
        {
            get { return _instancia; }
        }

        // LISTAR TRABAJADORES
        public List<MantenerTrabajadores> ListarTrabajadores()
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
                ORDER BY idtrabajador DESC;";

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

        // LISTAR TRABAJADORES ACTIVOS
        public List<MantenerTrabajadores> ListarTrabajadoresActivos()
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

        // INSERTAR TRABAJADOR
        public bool InsertarTrabajador(MantenerTrabajadores trabajador)
        {
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            const string sql = @"
                INSERT INTO trabajador
                (
                    codigotrabajador,
                    nombrecompleto,
                    cargo,
                    estado
                )
                VALUES
                (
                    @codigotrabajador,
                    @nombrecompleto,
                    @cargo,
                    @estado
                )
                RETURNING idtrabajador;";

            string estado = string.IsNullOrWhiteSpace(trabajador.estado)
                ? "Activo"
                : trabajador.estado;

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigotrabajador",
                    (object)trabajador.codigoTrabajador ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nombrecompleto",
                    (object)trabajador.nombreCompleto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cargo",
                    (object)trabajador.cargo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", estado);

                cn.Open();

                object resultado = cmd.ExecuteScalar();
                if (resultado != null && resultado != DBNull.Value)
                {
                    trabajador.idTrabajador = Convert.ToInt32(resultado);
                    return true;
                }

                return false;
            }
        }

        // ACTUALIZAR TRABAJADOR
        public bool ActualizarTrabajador(MantenerTrabajadores trabajador)
        {
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            const string sql = @"
                UPDATE trabajador
                SET
                    codigotrabajador = @codigotrabajador,
                    nombrecompleto = @nombrecompleto,
                    cargo = @cargo,
                    estado = @estado
                WHERE idtrabajador = @idtrabajador;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrabajador", trabajador.idTrabajador);
                cmd.Parameters.AddWithValue("@codigotrabajador",
                    (object)trabajador.codigoTrabajador ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nombrecompleto",
                    (object)trabajador.nombreCompleto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cargo",
                    (object)trabajador.cargo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado",
                    string.IsNullOrWhiteSpace(trabajador.estado) ? "Activo" : trabajador.estado);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // INHABILITAR TRABAJADOR
        public bool InhabilitarTrabajador(int idTrabajador)
        {
            const string sql = @"
                UPDATE trabajador
                SET estado = 'Inactivo'
                WHERE idtrabajador = @idtrabajador
                  AND estado = 'Activo';";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idtrabajador", idTrabajador);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}