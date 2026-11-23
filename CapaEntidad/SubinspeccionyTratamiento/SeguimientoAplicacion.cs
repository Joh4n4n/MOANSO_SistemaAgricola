namespace CapaEntidad.Fitosanidad
{
    /// <summary>Evolución y resultado posteriores a la aplicación, pantalla 15.</summary>
    public class SeguimientoAplicacion
    {
        public AplicacionTratamiento Aplicacion { get; set; }

        public string EvolucionObservada { get; set; }

        /// <summary>Respuesta Sí/No; null mientras no se haya seleccionado.</summary>
        public bool? PlantaRecuperada { get; set; }

        public string ResultadoFinal { get; set; }
    }
}
