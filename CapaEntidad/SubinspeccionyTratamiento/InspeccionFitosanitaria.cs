namespace CapaEntidad.Fitosanidad
{
    /// <summary>Hallazgo, presencia de incidencia y resultado de la pantalla 05.</summary>
    public class InspeccionFitosanitaria
    {
        public Modulo Modulo { get; set; }

        public string Hallazgo { get; set; }

        /// <summary>Respuesta Sí/No; null representa una respuesta aún no seleccionada.</summary>
        public bool? HayIncidencia { get; set; }

        public string Resultado { get; set; }
    }
}
