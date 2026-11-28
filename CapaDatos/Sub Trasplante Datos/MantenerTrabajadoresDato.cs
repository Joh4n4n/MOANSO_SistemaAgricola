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
                SELECT idtrabajador, codigotrabajador, nombres,
                       apellidos, documentoidentidad, rol,
                       estado, fecharegistro, fechainhabilitacion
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
						MantenerTrabajadores trabajador =
							new MantenerTrabajadores
							{
								IdTrabajador = Convert.ToInt32(
									dr["idtrabajador"]),

								CodigoTrabajador =
									dr["codigotrabajador"].ToString(),

								Nombres = dr["nombres"].ToString(),

								Apellidos = dr["apellidos"].ToString(),

								DocumentoIdentidad =
									dr["documentoidentidad"].ToString(),

								Rol = dr["rol"].ToString(),

								Estado = Convert.ToBoolean(
									dr["estado"]),

								FechaRegistro = Convert.ToDateTime(
									dr["fecharegistro"]),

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

		// LISTAR TRABAJADORES ACTIVOS
		public List<MantenerTrabajadores> ListarTrabajadoresActivos()
		{
			List<MantenerTrabajadores> lista =
				new List<MantenerTrabajadores>();

			const string sql = @"
                SELECT idtrabajador, codigotrabajador, nombres,
                       apellidos, documentoidentidad, rol,
                       estado, fecharegistro, fechainhabilitacion
                FROM trabajador
                WHERE estado = TRUE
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

								Nombres = dr["nombres"].ToString(),

								Apellidos = dr["apellidos"].ToString(),

								DocumentoIdentidad =
									dr["documentoidentidad"].ToString(),

								Rol = dr["rol"].ToString(),

								Estado = Convert.ToBoolean(
									dr["estado"]),

								FechaRegistro = Convert.ToDateTime(
									dr["fecharegistro"]),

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

		// INSERTAR TRABAJADOR
		public bool InsertarTrabajador(MantenerTrabajadores trabajador)
		{
			const string sql = @"
                INSERT INTO trabajador
                (
                    codigotrabajador,
                    nombres,
                    apellidos,
                    documentoidentidad,
                    rol,
                    estado,
                    fecharegistro
                )
                VALUES
                (
                    @codigo,
                    @nombres,
                    @apellidos,
                    @documento,
                    @rol,
                    TRUE,
                    CURRENT_TIMESTAMP
                )
                RETURNING idtrabajador;";

			using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
			using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
			{
				cmd.Parameters.AddWithValue(
					"@codigo", trabajador.CodigoTrabajador);

				cmd.Parameters.AddWithValue(
					"@nombres", trabajador.Nombres);

				cmd.Parameters.AddWithValue(
					"@apellidos", trabajador.Apellidos);

				cmd.Parameters.AddWithValue(
					"@documento", trabajador.DocumentoIdentidad);

				cmd.Parameters.AddWithValue(
					"@rol", trabajador.Rol);

				cn.Open();

				object resultado = cmd.ExecuteScalar();

				if (resultado != null)
				{
					trabajador.IdTrabajador =
						Convert.ToInt32(resultado);

					return true;
				}

				return false;
			}
		}

		// ACTUALIZAR TRABAJADOR
		public bool ActualizarTrabajador(
			MantenerTrabajadores trabajador)
		{
			const string sql = @"
                UPDATE trabajador
                SET
                    codigotrabajador = @codigo,
                    nombres = @nombres,
                    apellidos = @apellidos,
                    documentoidentidad = @documento,
                    rol = @rol,
                    estado = @estado,
                    fechainhabilitacion =
                        CASE WHEN @estado = TRUE
                             THEN NULL
                             ELSE fechainhabilitacion
                        END
                WHERE idtrabajador = @id;";

			using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
			using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
			{
				cmd.Parameters.AddWithValue(
					"@id", trabajador.IdTrabajador);

				cmd.Parameters.AddWithValue(
					"@codigo", trabajador.CodigoTrabajador);

				cmd.Parameters.AddWithValue(
					"@nombres", trabajador.Nombres);

				cmd.Parameters.AddWithValue(
					"@apellidos", trabajador.Apellidos);

				cmd.Parameters.AddWithValue(
					"@documento", trabajador.DocumentoIdentidad);

				cmd.Parameters.AddWithValue(
					"@rol", trabajador.Rol);

				cmd.Parameters.AddWithValue(
					"@estado", trabajador.Estado);

				cn.Open();

				return cmd.ExecuteNonQuery() > 0;
			}
		}

		// INHABILITAR TRABAJADOR
		public bool InhabilitarTrabajador(int idTrabajador)
		{
			const string sql = @"
                UPDATE trabajador
                SET
                    estado = FALSE,
                    fechainhabilitacion = CURRENT_TIMESTAMP
                WHERE idtrabajador = @id
                  AND estado = TRUE;";

			using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
			using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
			{
				cmd.Parameters.AddWithValue("@id", idTrabajador);

				cn.Open();

				return cmd.ExecuteNonQuery() > 0;
			}
		}
	}
}