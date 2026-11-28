using CapaDatos.Sub_Trasplante_Datos;
using CapaEntidad.Sub_Trasplante_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.Sub_Trasplante_Logica
{
    public class MantenerTrabajadoresLogica
    {
        
        private static readonly MantenerTrabajadoresLogica _instancia =
            new MantenerTrabajadoresLogica();

        public static MantenerTrabajadoresLogica Instancia
        {
            get { return _instancia; }
        }

        // LISTAR TRABAJADORES
        public List<MantenerTrabajadores> ListarTrabajadores()
        {
            return MantenerTrabajadoresDato.Instancia.ListarTrabajadores();
        }

        // LISTAR TRABAJADORES ACTIVOS
        public List<MantenerTrabajadores> ListarTrabajadoresActivos()
        {
            return MantenerTrabajadoresDato.Instancia.ListarTrabajadoresActivos();
        }

        // INSERTAR TRABAJADOR
        public bool InsertarTrabajador(MantenerTrabajadores trabajador)
        {
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            if (string.IsNullOrWhiteSpace(trabajador.CodigoTrabajador))
                throw new ArgumentException("El código del trabajador es obligatorio.");

            if (string.IsNullOrWhiteSpace(trabajador.Nombres))
                throw new ArgumentException("Los nombres del trabajador son obligatorios.");

            if (string.IsNullOrWhiteSpace(trabajador.Apellidos))
                throw new ArgumentException("Los apellidos del trabajador son obligatorios.");

            if (string.IsNullOrWhiteSpace(trabajador.DocumentoIdentidad))
                throw new ArgumentException("El documento de identidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(trabajador.Rol))
                throw new ArgumentException("Debe seleccionar el rol del trabajador.");

            return MantenerTrabajadoresDato.Instancia.InsertarTrabajador(trabajador);
        }

        // ACTUALIZAR TRABAJADOR
        public bool ActualizarTrabajador(MantenerTrabajadores trabajador)
        {
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            if (trabajador.IdTrabajador <= 0)
                throw new ArgumentException("Debe seleccionar un trabajador válido.");

            if (string.IsNullOrWhiteSpace(trabajador.CodigoTrabajador))
                throw new ArgumentException("El código del trabajador es obligatorio.");

            if (string.IsNullOrWhiteSpace(trabajador.Nombres))
                throw new ArgumentException("Los nombres son obligatorios.");

            if (string.IsNullOrWhiteSpace(trabajador.Apellidos))
                throw new ArgumentException("Los apellidos son obligatorios.");

            if (string.IsNullOrWhiteSpace(trabajador.DocumentoIdentidad))
                throw new ArgumentException("El documento de identidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(trabajador.Rol))
                throw new ArgumentException("Debe seleccionar un rol.");

            return MantenerTrabajadoresDato.Instancia.ActualizarTrabajador(trabajador);
        }

        // INHABILITAR TRABAJADOR
        public bool InhabilitarTrabajador(int idTrabajador)
        {
            if (idTrabajador <= 0)
                throw new ArgumentException("Debe seleccionar un trabajador válido.");

            return MantenerTrabajadoresDato.Instancia.InhabilitarTrabajador(idTrabajador);
        }
    }
}
    

