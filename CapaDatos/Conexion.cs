
using Npgsql;
using System;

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
            "Password=TUMISSFAVORITA;" +
            "SSL Mode=Require;" +
            "Trust Server Certificate=true;";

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
            catch (NpgsqlException ex)
            {
                Console.WriteLine("Error de conexión: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }
    }
}
