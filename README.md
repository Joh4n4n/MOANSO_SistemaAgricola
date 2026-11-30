# MOANSO Sistema Agrícola

## Configurar Supabase

1. Copia `MOANSO_SistemaAgricola/Supabase.connection.example.config` como `MOANSO_SistemaAgricola/Supabase.connection.config`.
2. Completa el host, el identificador del proyecto, el usuario y la contraseña de la base de datos. El archivo real está excluido de Git.
3. Reinicia Visual Studio y ejecuta la aplicación. El proyecto copia el archivo local a la carpeta de salida cuando existe.

También puedes definir `MOANSO_SUPABASE_CONNECTION` como variable de entorno; tiene prioridad sobre el archivo local. No subas credenciales al repositorio.

## Preparar datos de demostración

En el SQL Editor de Supabase, ejecuta primero `Base De datos codigo/Supabase_CompatibilidadAplicacion.sql` y luego `Base De datos codigo/Supabase_DatosDemo.sql`. El segundo script inserta registros sintéticos identificados con `DEMO-` y puede volver a ejecutarse sin duplicarlos.