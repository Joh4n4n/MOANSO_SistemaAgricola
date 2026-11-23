using System;

namespace CapaEntidad.Fitosanidad
{
    /// <summary>Datos de la aplicación realizada, según la pantalla 13.</summary>
    public class AplicacionTratamiento
    {
        public Tratamiento Tratamiento { get; set; }

        /// <summary>Fecha capturada; null mientras no se haya seleccionado.</summary>
        public DateTime? FechaAplicacion { get; set; }

        public string ProductoAplicado { get; set; }

        // La fuente no define unidad ni formato numérico de la dosis o el área.
        public string DosisAplicada { get; set; }

        public string AreaAplicada { get; set; }
    }
}
