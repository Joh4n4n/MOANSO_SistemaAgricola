namespace CapaEntidad.Fitosanidad
{
    /// <summary>Estado y muestras descritos en campo, según la pantalla 03.</summary>
    public class ObservacionCampo
    {
        public Modulo Modulo { get; set; }

        public string EstadoGeneralObservado { get; set; }

        // Descripción del área de obtención de la muestra; no presupone una medida.
        public string AreaDano { get; set; }

        public string MuestrasTomadas { get; set; }
    }
}
