using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logAjusteTratamiento
    {
        private static readonly logAjusteTratamiento _instancia = new logAjusteTratamiento();
        public static logAjusteTratamiento Instancia => _instancia;

        public List<AjusteTratamiento> ListarAjustes()
        {
            return DatAjusteTratamiento.Instancia.ListarAjustes();
        }

        private bool ValidarAjuste(AjusteTratamiento obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos del ajuste inválidos.";
                return false;
            }

            if (obj.idTratamiento <= 0)
            {
                mensaje = "Debe asociar el ajuste a un tratamiento válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.motivoAjuste))
            {
                mensaje = "Debe indicar el motivo del ajuste.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.detalleAjuste))
            {
                mensaje = "Debe ingresar el detalle del ajuste.";
                return false;
            }

            if (obj.fechaAjuste == default(DateTime))
            {
                obj.fechaAjuste = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarAjuste(AjusteTratamiento obj, out string mensaje)
        {
            if (!ValidarAjuste(obj, out mensaje)) return false;

            bool ok = DatAjusteTratamiento.Instancia.InsertarAjuste(obj);
            mensaje = ok ? "Ajuste de tratamiento registrado correctamente." : "No se pudo registrar el ajuste.";
            return ok;
        }

        public bool EditarAjuste(AjusteTratamiento obj, out string mensaje)
        {
            if (obj == null || obj.idAjuste <= 0)
            {
                mensaje = "Seleccione un ajuste válido para editar.";
                return false;
            }

            if (!ValidarAjuste(obj, out mensaje)) return false;

            bool ok = DatAjusteTratamiento.Instancia.EditarAjuste(obj);
            mensaje = ok ? "Ajuste actualizado correctamente." : "No se pudo actualizar el ajuste.";
            return ok;
        }

        public bool InhabilitarAjuste(int idAjuste, out string mensaje)
        {
            if (idAjuste <= 0)
            {
                mensaje = "Seleccione un ajuste válido para inhabilitar.";
                return false;
            }

            bool ok = DatAjusteTratamiento.Instancia.InhabilitarAjuste(idAjuste);
            mensaje = ok ? "Ajuste inhabilitado correctamente." : "No se pudo inhabilitar el ajuste.";
            return ok;
        }
    }
}
