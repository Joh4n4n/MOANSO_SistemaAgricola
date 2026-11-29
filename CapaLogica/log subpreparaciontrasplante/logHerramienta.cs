using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logHerramienta
    {
        private static readonly logHerramienta _instancia = new logHerramienta();
        public static logHerramienta Instancia => _instancia;

        public List<Herramienta> ListarHerramientas()
        {
            return datHerramienta.Instancia.ListarHerramientas();
        }

        private bool ValidarHerramienta(Herramienta obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos de herramienta inválidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoHerramienta))
            {
                mensaje = "Debe ingresar el código de la herramienta.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.nombreHerramienta))
            {
                mensaje = "Debe ingresar el nombre de la herramienta.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.unidadMedida))
            {
                mensaje = "Debe indicar la unidad de medida.";
                return false;
            }

            if (obj.stockDisponible < 0)
            {
                mensaje = "El stock disponible no puede ser negativo.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.disponibilidad))
            {
                obj.disponibilidad = obj.stockDisponible > 0 ? "Disponible" : "No disponible";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarHerramienta(Herramienta obj, out string mensaje)
        {
            if (!ValidarHerramienta(obj, out mensaje)) return false;

            bool ok = datHerramienta.Instancia.InsertarHerramienta(obj);
            mensaje = ok ? "Herramienta registrada correctamente." : "No se pudo registrar la herramienta.";
            return ok;
        }

        public bool EditarHerramienta(Herramienta obj, out string mensaje)
        {
            if (obj == null || obj.idHerramienta <= 0)
            {
                mensaje = "Seleccione una herramienta válida para editar.";
                return false;
            }

            if (!ValidarHerramienta(obj, out mensaje)) return false;

            bool ok = datHerramienta.Instancia.EditarHerramienta(obj);
            mensaje = ok ? "Herramienta actualizada correctamente." : "No se pudo actualizar la herramienta.";
            return ok;
        }

        public bool InhabilitarHerramienta(int idHerramienta, out string mensaje)
        {
            if (idHerramienta <= 0)
            {
                mensaje = "Seleccione una herramienta válida para inhabilitar.";
                return false;
            }

            bool ok = datHerramienta.Instancia.InhabilitarHerramienta(idHerramienta);
            mensaje = ok ? "Herramienta inhabilitada correctamente." : "No se pudo inhabilitar la herramienta.";
            return ok;
        }
    }
}
