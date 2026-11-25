using CapaDatos.dat_Sub_Seguimiento;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_Sub_Seguimiento
{
    public class logPlantaSeguimiento
    {
        private static readonly logPlantaSeguimiento _instancia = new logPlantaSeguimiento();

        public static logPlantaSeguimiento Instancia
        {
            get { return _instancia; }
        }
        public List<Planta> ListarPlantas()
        {
            return datPlantaSeguimiento.Instancia.ListarPlantas();
        }

        public List<Planta> BuscarPlantaPorCodigo(string codigo)
        {
            return datPlantaSeguimiento.Instancia.BuscarPlantaPorCodigo(codigo ?? string.Empty);
        }

        public bool InsertarPlanta(Planta pl)
        {
            if (pl == null)
                throw new ArgumentNullException(nameof(pl));

            if (string.IsNullOrWhiteSpace(pl.codigoPlanta))
                throw new ArgumentException("El código de la planta es obligatorio.");

            if (string.IsNullOrWhiteSpace(pl.NombreComun))
                throw new ArgumentException("El nombre común de la planta es obligatorio.");

            if (string.IsNullOrWhiteSpace(pl.Activo))
                pl.Activo = "Activo";

            return datPlantaSeguimiento.Instancia.InsertarPlanta(pl);
        }

        public bool EditarPlanta(Planta pl)
        {
            if (pl == null)
                throw new ArgumentNullException(nameof(pl));

            if (pl.idPlanta <= 0)
                throw new ArgumentException("Debe seleccionar una planta válida para editar.");

            if (string.IsNullOrWhiteSpace(pl.codigoPlanta))
                throw new ArgumentException("El código de la planta es obligatorio.");

            if (string.IsNullOrWhiteSpace(pl.NombreComun))
                throw new ArgumentException("El nombre común de la planta es obligatorio.");

            return datPlantaSeguimiento.Instancia.EditarPlanta(pl);
        }

        public bool InhabilitarPlanta(int idPlanta)
        {
            if (idPlanta <= 0)
                throw new ArgumentException("Debe seleccionar una planta válida para inhabilitar.");

            return datPlantaSeguimiento.Instancia.InhabilitarPlanta(idPlanta);
        }

    }
}
