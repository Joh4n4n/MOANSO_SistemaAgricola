using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logTratamiento
    {
        private static readonly logTratamiento _instancia = new logTratamiento();
        public static logTratamiento Instancia => _instancia;

        public List<Tratamiento> ListarTratamientos()
        {
            return datTratamiento.Instancia.ListarTratamientos();
        }

        public bool RegistrarTratamiento(Tratamiento obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Los datos del tratamiento no son válidos.";
                return false;
            }

            if (obj.idModulo <= 0)
            {
                mensaje = "Debe seleccionar un módulo válido.";
                return false;
            }

            if (obj.idDesviacion <= 0)
            {
                mensaje = "Debe seleccionar una desviación válida.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.diagnosticoGeneral))
            {
                mensaje = "Debe ingresar el diagnóstico general del tratamiento.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoverificacion))
            {
                obj.estadoverificacion = "Pendiente";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            if (obj.fechaRegistro == default(DateTime))
            {
                obj.fechaRegistro = DateTime.Now;
            }

            if (obj.plagas == null) obj.plagas = new List<TratamientoPlaga>();
            if (obj.productos == null) obj.productos = new List<TratamientoProducto>();
            if (obj.plagas.Any(p => p == null || p.idPlagaEnfermedad <= 0) ||
                obj.productos.Any(p => p == null || p.idProducto <= 0 || string.IsNullOrWhiteSpace(p.dosisPropuesta)))
            {
                mensaje = "Revise las plagas y productos seleccionados en el tratamiento.";
                return false;
            }

            bool ok = datTratamiento.Instancia.InsertarTratamiento(obj);
            mensaje = ok ? "Tratamiento registrado correctamente." : "No se pudo registrar el tratamiento.";
            return ok;
        }

        public bool VerificarTratamiento(int idTratamiento, string nuevoEstado, out string mensaje)
        {
            mensaje = string.Empty;

            if (idTratamiento <= 0)
            {
                mensaje = "Seleccione un tratamiento válido para verificar.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(nuevoEstado))
            {
                mensaje = "Debe indicar el estado de verificación.";
                return false;
            }

            bool ok = datTratamiento.Instancia.ActualizarEstadoVerificacion(idTratamiento, nuevoEstado.Trim());
            mensaje = ok ? "Estado de verificación actualizado." : "No se pudo actualizar el estado de verificación.";
            return ok;
        }
    }
}
