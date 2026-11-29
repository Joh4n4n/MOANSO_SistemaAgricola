using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logMuestraAreaDano
    {
        private static readonly logMuestraAreaDano _instancia = new logMuestraAreaDano();
        public static logMuestraAreaDano Instancia => _instancia;

        public List<MuestraAreaDano> ListarMuestras()
        {
            return datMuestraAreaDano.Instancia.ListarMuestras();
        }

        private bool ValidarMuestra(MuestraAreaDano obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos de la muestra inválidos.";
                return false;
            }

            if (obj.idTratamiento <= 0)
            {
                mensaje = "Debe asociar la muestra a un tratamiento válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoMuestra))
            {
                mensaje = "Debe ingresar el código de la muestra.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.areaAfectada))
            {
                mensaje = "Debe indicar el área afectada.";
                return false;
            }

            if (obj.fechaToma == default(DateTime))
            {
                obj.fechaToma = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarMuestra(MuestraAreaDano obj, out string mensaje)
        {
            if (!ValidarMuestra(obj, out mensaje)) return false;

            bool ok = datMuestraAreaDano.Instancia.InsertarMuestra(obj);
            mensaje = ok ? "Muestra registrada correctamente." : "No se pudo registrar la muestra.";
            return ok;
        }

        public bool EditarMuestra(MuestraAreaDano obj, out string mensaje)
        {
            if (obj == null || obj.idMuestra <= 0)
            {
                mensaje = "Seleccione una muestra válida para editar.";
                return false;
            }

            if (!ValidarMuestra(obj, out mensaje)) return false;

            bool ok = datMuestraAreaDano.Instancia.EditarMuestra(obj);
            mensaje = ok ? "Muestra actualizada correctamente." : "No se pudo actualizar la muestra.";
            return ok;
        }

        public bool InhabilitarMuestra(int idMuestra, out string mensaje)
        {
            if (idMuestra <= 0)
            {
                mensaje = "Seleccione una muestra válida para inhabilitar.";
                return false;
            }

            bool ok = datMuestraAreaDano.Instancia.InhabilitarMuestra(idMuestra);
            mensaje = ok ? "Muestra inhabilitada correctamente." : "No se pudo inhabilitar la muestra.";
            return ok;
        }
    }
}
