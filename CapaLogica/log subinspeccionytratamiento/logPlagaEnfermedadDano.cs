using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logPlagaEnfermedadDano
    {
        private static readonly logPlagaEnfermedadDano _instancia = new logPlagaEnfermedadDano();
        public static logPlagaEnfermedadDano Instancia => _instancia;

        public List<PlagaEnfermedadDano> ListarPlagas()
        {
            return datPlagaEnfermedadDano.Instancia.ListarPlagas();
        }

        private bool ValidarPlaga(PlagaEnfermedadDano obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos inválidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigo))
            {
                mensaje = "Debe ingresar el código.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.nombre))
            {
                mensaje = "Debe ingresar el nombre de la plaga, enfermedad o daño.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.categoria))
            {
                mensaje = "Debe seleccionar una categoría.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.severidad))
            {
                mensaje = "Debe seleccionar una severidad.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarPlaga(PlagaEnfermedadDano obj, out string mensaje)
        {
            if (!ValidarPlaga(obj, out mensaje)) return false;

            bool ok = datPlagaEnfermedadDano.Instancia.InsertarPlaga(obj);
            mensaje = ok ? "Registro guardado correctamente." : "No se pudo guardar el registro.";
            return ok;
        }

        public bool EditarPlaga(PlagaEnfermedadDano obj, out string mensaje)
        {
            if (obj == null || obj.idPlagaEnfermedad <= 0)
            {
                mensaje = "Seleccione un registro válido para editar.";
                return false;
            }

            if (!ValidarPlaga(obj, out mensaje)) return false;

            bool ok = datPlagaEnfermedadDano.Instancia.EditarPlaga(obj);
            mensaje = ok ? "Registro actualizado correctamente." : "No se pudo actualizar el registro.";
            return ok;
        }

        public bool InhabilitarPlaga(int idPlagaEnfermedad, out string mensaje)
        {
            if (idPlagaEnfermedad <= 0)
            {
                mensaje = "Seleccione un registro válido para inhabilitar.";
                return false;
            }

            bool ok = datPlagaEnfermedadDano.Instancia.InhabilitarPlaga(idPlagaEnfermedad);
            mensaje = ok ? "Registro inhabilitado correctamente." : "No se pudo inhabilitar el registro.";
            return ok;
        }
    }
}
