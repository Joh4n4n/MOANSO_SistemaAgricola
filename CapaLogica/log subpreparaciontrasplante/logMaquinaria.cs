using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logMaquinaria
    {
        private static readonly logMaquinaria _instancia = new logMaquinaria();
        public static logMaquinaria Instancia => _instancia;

        public List<Maquinaria> ListarMaquinarias()
        {
            return datMaquinaria.Instancia.ListarMaquinarias();
        }

        private bool ValidarMaquinaria(Maquinaria obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos de maquinaria inválidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoMaquinaria))
            {
                mensaje = "Debe ingresar el código de la maquinaria.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.nombreMaquinaria))
            {
                mensaje = "Debe ingresar el nombre de la maquinaria.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.tipoMaquinaria))
            {
                mensaje = "Debe indicar el tipo de maquinaria.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.disponibilidad))
            {
                obj.disponibilidad = "Disponible";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarMaquinaria(Maquinaria obj, out string mensaje)
        {
            if (!ValidarMaquinaria(obj, out mensaje)) return false;

            bool ok = datMaquinaria.Instancia.InsertarMaquinaria(obj);
            mensaje = ok ? "Maquinaria registrada correctamente." : "No se pudo registrar la maquinaria.";
            return ok;
        }

        public bool EditarMaquinaria(Maquinaria obj, out string mensaje)
        {
            if (obj == null || obj.idMaquinaria <= 0)
            {
                mensaje = "Seleccione una maquinaria válida para editar.";
                return false;
            }

            if (!ValidarMaquinaria(obj, out mensaje)) return false;

            bool ok = datMaquinaria.Instancia.EditarMaquinaria(obj);
            mensaje = ok ? "Maquinaria actualizada correctamente." : "No se pudo actualizar la maquinaria.";
            return ok;
        }

        public bool InhabilitarMaquinaria(int idMaquinaria, out string mensaje)
        {
            if (idMaquinaria <= 0)
            {
                mensaje = "Seleccione una maquinaria válida para inhabilitar.";
                return false;
            }

            bool ok = datMaquinaria.Instancia.InhabilitarMaquinaria(idMaquinaria);
            mensaje = ok ? "Maquinaria inhabilitada correctamente." : "No se pudo inhabilitar la maquinaria.";
            return ok;
        }
    }
}
