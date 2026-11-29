using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logAplicacionTratamiento
    {
        private static readonly logAplicacionTratamiento _instancia = new logAplicacionTratamiento();
        public static logAplicacionTratamiento Instancia => _instancia;

        public List<AplicacionTratamiento> ListarAplicaciones()
        {
            return datAplicacionTratamiento.Instancia.ListarAplicaciones();
        }

        public bool RegistrarAplicacion(AplicacionTratamiento obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Los datos de la aplicación no son válidos.";
                return false;
            }

            if (obj.idTratamiento <= 0)
            {
                mensaje = "Debe seleccionar un tratamiento para registrar su aplicación.";
                return false;
            }

            if (obj.idProducto <= 0)
            {
                mensaje = "Debe seleccionar un producto a aplicar.";
                return false;
            }

            if (obj.dosisAplicada <= 0)
            {
                mensaje = "La dosis aplicada debe ser mayor a cero.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoAplicacion))
            {
                obj.estadoAplicacion = "Aplicado";
            }

            if (obj.fechaAplicacion == default(DateTime))
            {
                obj.fechaAplicacion = DateTime.Now;
            }

            bool ok = datAplicacionTratamiento.Instancia.InsertarAplicacion(obj);
            mensaje = ok ? "Aplicación de tratamiento registrada correctamente." : "No se pudo registrar la aplicación.";
            return ok;
        }
    }
}
