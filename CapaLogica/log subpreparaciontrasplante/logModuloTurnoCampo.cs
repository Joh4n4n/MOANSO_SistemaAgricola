using CapaDatos.dat_Subpreparaciontrasplante;
using CapaEntidad.SubPreparacionTrasplante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subpreparaciontrasplante
{
    public class logModuloTurnoCampo
    {
        private static readonly logModuloTurnoCampo _instancia = new logModuloTurnoCampo();
        public static logModuloTurnoCampo Instancia => _instancia;

        public List<ModuloTurnoCampo> ListarModulosTurno()
        {
            return datModuloTurnoCampo.Instancia.ListarModulosTurno();
        }

        private bool ValidarModuloTurno(ModuloTurnoCampo obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos del módulo/turno inválidos.";
                return false;
            }

            if (obj.idModulo <= 0)
            {
                mensaje = "Debe seleccionar un módulo válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.turno))
            {
                mensaje = "Debe seleccionar o ingresar el turno.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.estadoModulo))
            {
                mensaje = "Debe indicar el estado del módulo.";
                return false;
            }

            if (obj.fechaTurno == default(DateTime))
            {
                obj.fechaTurno = DateTime.Now;
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarModuloTurno(ModuloTurnoCampo obj, out string mensaje)
        {
            if (!ValidarModuloTurno(obj, out mensaje)) return false;

            bool ok = datModuloTurnoCampo.Instancia.InsertarModuloTurno(obj);
            mensaje = ok ? "Módulo y turno registrado correctamente." : "No se pudo registrar el módulo y turno.";
            return ok;
        }

        public bool EditarModuloTurno(ModuloTurnoCampo obj, out string mensaje)
        {
            if (obj == null || obj.idModuloTurno <= 0)
            {
                mensaje = "Seleccione un registro válido para editar.";
                return false;
            }

            if (!ValidarModuloTurno(obj, out mensaje)) return false;

            bool ok = datModuloTurnoCampo.Instancia.EditarModuloTurno(obj);
            mensaje = ok ? "Módulo y turno actualizado correctamente." : "No se pudo actualizar el registro.";
            return ok;
        }

        public bool InhabilitarModuloTurno(int idModuloTurno, out string mensaje)
        {
            if (idModuloTurno <= 0)
            {
                mensaje = "Seleccione un registro válido para inhabilitar.";
                return false;
            }

            bool ok = datModuloTurnoCampo.Instancia.InhabilitarModuloTurno(idModuloTurno);
            mensaje = ok ? "Registro inhabilitado correctamente." : "No se pudo inhabilitar el registro.";
            return ok;
        }
    }
}
