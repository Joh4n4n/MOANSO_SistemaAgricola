using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Conexion
    {
        private static readonly Conexion _instancia = new Conexion();

        public static Conexion Instancia
        {
            get { return _instancia; }
        }

        private readonly string cadena =
            "Host=aws-0-us-east-2.pooler.supabase.com;" +
            "Port=6543;" +
            "Database=postgres;" +
            "Username=postgres.kmppednirbfscdajxtss;" +
            "Password=TU_CONTRASEÑA;" +
            "SSL Mode=Require;";

        public NpgsqlConnection Conectar()
        {
            return new NpgsqlConnection(cadena);
        }

        public bool ProbarConexion()
        {
            try
            {
                using (NpgsqlConnection cn = Conectar())
                {
                    cn.Open();
                    return true;
                }
            }
            catch (NpgsqlException)
            {
                return false;
            }
        }
    }



}
