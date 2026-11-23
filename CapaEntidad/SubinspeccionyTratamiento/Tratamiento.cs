namespace CapaEntidad.Fitosanidad
{
    /// <summary>Propuesta compartida por las pantallas 06 a 11.</summary>
    public class Tratamiento
    {
        public Modulo Modulo { get; set; }

        // Aporta los hallazgos y el resultado consultados en la revisión.
        // No establece que la incidencia tenga una identidad independiente.
        public InspeccionFitosanitaria Inspeccion { get; set; }

        /// <summary>Tratamiento o medida de control, también al corregir la propuesta.</summary>
        public string Descripcion { get; set; }

        public string ProductosPropuestos { get; set; }

        // Catálogo completo pendiente; no se asigna un estado por defecto.
        public string Estado { get; set; }

        /// <summary>Respuesta de revisión; no equivale por sí sola a una aprobación.</summary>
        public bool? EsAdecuado { get; set; }
    }
}
