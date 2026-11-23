namespace CapaEntidad.Fitosanidad
{
    /// <summary>Ficha y estado fitosanitario consultados en las pantallas 01 y 02.</summary>
    public class FichaModulo
    {
        public Modulo Modulo { get; set; }

        // No equivale al indicador administrativo Modulo.activo.
        public string EstadoActual { get; set; }

        public string InformacionFicha { get; set; }
    }
}
