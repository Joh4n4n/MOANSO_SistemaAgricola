using CapaEntidad.Sub_Seguimiento;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos.dat_Sub_Seguimiento
{
    public class datCaracteristicasEvaluacionSeguimiento
    {
        private static readonly datCaracteristicasEvaluacionSeguimiento _instancia = new datCaracteristicasEvaluacionSeguimiento();

        public static datCaracteristicasEvaluacionSeguimiento Instancia
        {
            get { return _instancia; }
        }

        public List<CaracteristicasEvaluacion> ListarCaracteristicasEvaluacion()
        {
            List<CaracteristicasEvaluacion> lista = new List<CaracteristicasEvaluacion>();
            const string sql = @"
                SELECT caracteristicasevaluacionid AS idcaracteristicaevaluacion, descripcion
                FROM caracteristicasevaluacion
                ORDER BY caracteristicasevaluacionid;";

            using (NpgsqlConnection cn = Conexion.Instancia.Conectar())
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, cn))
            {
                cn.Open();
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        CaracteristicasEvaluacion car = new CaracteristicasEvaluacion
                        {
                            IdCaracteristica = Convert.ToInt32(dr["idcaracteristicaevaluacion"]),
                            Descripcion = dr["descripcion"]?.ToString() ?? string.Empty
                        };
                        lista.Add(car);
                    }
                }
            }

            return lista;
        }
    }
}

