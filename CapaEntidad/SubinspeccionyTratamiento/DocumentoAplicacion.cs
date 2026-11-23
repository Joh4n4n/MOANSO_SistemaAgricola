namespace CapaEntidad.Fitosanidad
{
    /// <summary>Documento y resultados de la aplicación, según la pantalla 14.</summary>
    public class DocumentoAplicacion
    {
        public AplicacionTratamiento Aplicacion { get; set; }

        // Texto de la columna Documento; su estructura o formato no están definidos.
        public string Documento { get; set; }

        public string ResultadosParaComunicar { get; set; }
    }
}
