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
            get { return Conexion._instancia; }

        }




        public NpgsqlConnection Conectar()
        {
            string cadena = "Host=aws-0-TU_REGION.pooler.supabase.com;" +
                "Port=6543;" +
                "Database=postgres;" +
                "Username=postgres.kmppednirbfscdajxtss;" +
                "Password=TUMISSFAVORITA;" +
                "SSL Mode=Require;Trust Server Certificate=true;";

            NpgsqlConnection cn = new NpgsqlConnection(cadena);
            return cn;
        }
    }



}
