namespace CapaEntidad.Fitosanidad
{
    /// <summary>Información de consulta del informe de la pantalla 04.</summary>
    /// <remarks>
    /// No reemplaza a Sub_Seguimiento.Desviacion. La composición del informe
    /// a partir de las desviaciones existentes está pendiente de especificación.
    /// </remarks>
    public class InformeDesviacion
    {
        public Modulo Modulo { get; set; }

        public string Referencia { get; set; }

        public string InformacionConsultada { get; set; }
    }
}
