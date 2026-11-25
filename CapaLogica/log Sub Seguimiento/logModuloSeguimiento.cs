using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logModuloSeguimiento
    {
        private static readonly logModuloSeguimiento _instancia = new logModuloSeguimiento();

        public static logModuloSeguimiento Instancia
        {
            get { return _instancia; }
        }
        public List<Modulo> ListarModulos()
        {
            return datModuloSeguimiento.Instancia.ListarModulos();
        }

        public List<Modulo> BuscarModuloPorCodigo(string codigo)
        {
            return datModuloSeguimiento.Instancia.BuscarModuloPorCodigo(codigo ?? string.Empty);
        }

        public bool InsertarModulo(Modulo mod)
        {
            if (mod == null)
                throw new ArgumentNullException(nameof(mod));

            if (string.IsNullOrWhiteSpace(mod.Codigo))
                throw new ArgumentException("El código del módulo es obligatorio.");

            if (string.IsNullOrWhiteSpace(mod.NombreModulo))
                throw new ArgumentException("El nombre del módulo es obligatorio.");

            if (string.IsNullOrWhiteSpace(mod.activo))
                mod.activo = "Activo";

            return datModuloSeguimiento.Instancia.InsertarModulo(mod);
        }

        public bool EditarModulo(Modulo mod)
        {
            if (mod == null)
                throw new ArgumentNullException(nameof(mod));

            if (mod.idModulo <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido para editar.");

            if (string.IsNullOrWhiteSpace(mod.Codigo))
                throw new ArgumentException("El código del módulo es obligatorio.");

            if (string.IsNullOrWhiteSpace(mod.NombreModulo))
                throw new ArgumentException("El nombre del módulo es obligatorio.");

            return datModuloSeguimiento.Instancia.EditarModulo(mod);
        }

        public bool InhabilitarModulo(int idModulo)
        {
            if (idModulo <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido para inhabilitar.");

            return datModuloSeguimiento.Instancia.InhabilitarModulo(idModulo);
        }
    }
}
