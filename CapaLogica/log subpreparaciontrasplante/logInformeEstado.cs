using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logInformeEstado
    {
        private static readonly logInformeEstado _instancia = new logInformeEstado();
        public static logInformeEstado Instancia => _instancia;

        public List<InformeEstado> ListarInformes()
        {
            return datInformeEstado.Instancia.ListarInformes();
        }

        public bool RegistrarInforme(InformeEstado obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Los datos del informe de estado no son válidos.";
                return false;
            }

            if (obj.idModuloTurno <= 0)
            {
                mensaje = "Debe seleccionar un módulo y turno en campo válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.condicionCampo))
            {
                mensaje = "Debe ingresar la condición del campo.";
                return false;
            }

            if (obj.fechaInforme == default(DateTime))
            {
                obj.fechaInforme = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoInforme))
            {
                obj.estadoInforme = "Registrado";
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            bool ok = datInformeEstado.Instancia.InsertarInforme(obj);
            mensaje = ok ? "Informe de estado registrado correctamente." : "No se pudo registrar el informe de estado.";
            return ok;
        }
    }
}
