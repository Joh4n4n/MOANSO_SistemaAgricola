using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class RegistTrasplanteLogica
    {
        private static readonly RegistTrasplanteLogica _instancia =
            new RegistTrasplanteLogica();

        public static RegistTrasplanteLogica Instancia
        {
            get { return _instancia; }
        }

        // LISTAR TRASPLANTES
        public List<RegistTrasplante> ListarTrasplantes()
        {
            return RegistTrasplanteDato.Instancia.ListarTrasplantes();
        }

        // OBTENER TRASPLANTE POR ID
        public RegistTrasplante ObtenerPorId(int idTrasplante)
        {
            if (idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            return RegistTrasplanteDato.Instancia.ObtenerPorId(idTrasplante);
        }

        // INSERTAR TRASPLANTE
        public bool InsertarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));

            if (string.IsNullOrWhiteSpace(trasplante.codigoTrasplante))
                throw new ArgumentException("El código del trasplante es obligatorio.");

            if (trasplante.idModulo <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido.");

            if (trasplante.cantidadPlantas <= 0)
                throw new ArgumentException("La cantidad de plantas trasplantadas debe ser mayor que cero.");

            if (trasplante.fechaTrasplante == default(DateTime))
                trasplante.fechaTrasplante = DateTime.Now;

            if (string.IsNullOrWhiteSpace(trasplante.estado))
                trasplante.estado = "Registrado";

            if (string.IsNullOrWhiteSpace(trasplante.activo))
                trasplante.activo = "Activo";

            return RegistTrasplanteDato.Instancia.InsertarTrasplante(trasplante);
        }

        // REGISTRAR FINALIZACION
        public bool RegistrarFinalizacion(int idTrasplante)
        {
            if (idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");

            return RegistTrasplanteDato.Instancia.RegistrarFinalizacion(idTrasplante);
        }

        public bool ActualizarTrasplante(RegistTrasplante trasplante)
        {
            if (trasplante == null)
                throw new ArgumentNullException(nameof(trasplante));
            if (trasplante.idTrasplante <= 0)
                throw new ArgumentException("Debe seleccionar un trasplante válido.");
            if (string.IsNullOrWhiteSpace(trasplante.codigoTrasplante))
                throw new ArgumentException("El código del trasplante es obligatorio.");
            if (trasplante.idModulo <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido.");
            if (trasplante.cantidadPlantas <= 0)
                throw new ArgumentException("La cantidad de plantas trasplantadas debe ser mayor que cero.");
            if (trasplante.fechaTrasplante == default(DateTime))
                throw new ArgumentException("La fecha del trasplante es obligatoria.");
            if (string.IsNullOrWhiteSpace(trasplante.estado))
                throw new ArgumentException("El estado del trasplante es obligatorio.");

            return RegistTrasplanteDato.Instancia.ActualizarTrasplante(trasplante);
        }
    }
}
