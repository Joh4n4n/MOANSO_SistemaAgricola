using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad.SubinspeccionyTratamiento
{
    public class ProductoAplicar
    {
        public int idProducto {  get; set; }

        public string codigoProducto { get; set; }

        public string nombreProducto { get; set; }

        public string principioActivo { get; set; }

        public string unidadMedida { get; set; }

        public decimal stockDisponible { get; set; }

        public string activo {  get; set; }
    }
}
