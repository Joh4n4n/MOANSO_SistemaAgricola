
using Npgsql;
using System;
using System.Configuration;
using System.IO;
using System.Xml;

namespace CapaDatos
{
    public class Conexion
    {
        private static readonly Conexion _instancia = new Conexion();

        public static Conexion Instancia
        {
            get { return _instancia; }
        }

        public NpgsqlConnection Conectar()
        {
            string cadena = Environment.GetEnvironmentVariable("MOANSO_SUPABASE_CONNECTION");
            if (string.IsNullOrWhiteSpace(cadena))
            {
                ConnectionStringSettings configuracion =
                    ConfigurationManager.ConnectionStrings["Supabase"];
                cadena = configuracion == null ? null : configuracion.ConnectionString;
            }

            if (string.IsNullOrWhiteSpace(cadena))
                cadena = LeerConfiguracionLocal();

            if (string.IsNullOrWhiteSpace(cadena))
                throw new InvalidOperationException(
                    "Falta configurar Supabase. Defina MOANSO_SUPABASE_CONNECTION o copie Supabase.connection.example.config como Supabase.connection.config y complete sus datos locales.");

            // Supabase transaction pooler can close idle pooled sessions. A fresh
            // connection avoids reusing a dead socket that fails on the first read.
            var opciones = new NpgsqlConnectionStringBuilder(cadena)
            {
                Pooling = false,
                Timeout = 20,
                CommandTimeout = 30,
                KeepAlive = 30
            };

            return new NpgsqlConnection(opciones.ConnectionString);
        }

        private static string LeerConfiguracionLocal()
        {
            string ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Supabase.connection.config");
            if (!File.Exists(ruta))
                return null;

            XmlDocument documento = new XmlDocument();
            documento.XmlResolver = null;
            documento.Load(ruta);

            XmlNode entrada = documento.SelectSingleNode(
                "/connectionStrings/add[@name='Supabase']");
            XmlAttribute cadena = entrada?.Attributes?["connectionString"];
            return cadena?.Value;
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
            catch (Exception ex)
            {
                Console.WriteLine("Error de conexión a Supabase: " + ex.GetBaseException().Message);
                return false;
            }
        }
    }
}
