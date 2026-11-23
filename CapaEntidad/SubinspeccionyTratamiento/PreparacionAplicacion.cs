namespace CapaEntidad.Fitosanidad
{
    /// <summary>Productos, equipos y referencia de solicitud de la pantalla 12.</summary>
    public class PreparacionAplicacion
    {
        public Tratamiento Tratamiento { get; set; }

        public string ProductosAPreparar { get; set; }

        public string EquiposAPreparar { get; set; }

        // Texto o referencia: no presupone una entidad de inventario ni un envío.
        public string SolicitudProductos { get; set; }
    }
}
