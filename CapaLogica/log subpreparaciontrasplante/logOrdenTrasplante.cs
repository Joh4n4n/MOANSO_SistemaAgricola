using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logOrdenTrasplante
    {
        private static readonly logOrdenTrasplante _instancia = new logOrdenTrasplante();
        public static logOrdenTrasplante Instancia => _instancia;

        public List<OrdenTrasplante> ListarOrdenes()
        {
            return datOrdenTrasplante.Instancia.ListarOrdenes();
        }

        public bool RegistrarOrden(OrdenTrasplante obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Los datos de la orden de trasplante no son válidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoOrden))
            {
                mensaje = "Debe ingresar el código de la orden de trasplante.";
                return false;
            }

            if (obj.idSolicitud <= 0)
            {
                mensaje = "Debe asociar la orden a una solicitud de recursos válida.";
                return false;
            }

            if (obj.idInformeEstado <= 0)
            {
                mensaje = "Debe asociar la orden a un informe de estado válido.";
                return false;
            }

            if (obj.fechaEmision == default(DateTime))
            {
                obj.fechaEmision = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoOrden))
            {
                obj.estadoOrden = "Emitida";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            bool ok = datOrdenTrasplante.Instancia.InsertarOrden(obj);
            mensaje = ok ? "Orden de trasplante registrada correctamente." : "No se pudo registrar la orden de trasplante.";
            return ok;
        }
    }
}
