using CapaDatos.dat_SubInspeccionytratamiento;
using CapaEntidad.SubinspeccionyTratamiento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica.log_subinspeccionytratamiento
{
    public class logProductoAplicar
    {
        private static readonly logProductoAplicar _instancia = new logProductoAplicar();
        public static logProductoAplicar Instancia => _instancia;

        public List<ProductoAplicar> ListarProductos()
        {
            return datProductoAplicar.Instancia.ListarProductos();
        }

        private bool ValidarProducto(ProductoAplicar obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null)
            {
                mensaje = "Datos del producto inválidos.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.codigoProducto))
            {
                mensaje = "Debe ingresar el código del producto.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.nombreProducto))
            {
                mensaje = "Debe ingresar el nombre del producto.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.unidadMedida))
            {
                mensaje = "Debe indicar la unidad de medida.";
                return false;
            }

            if (obj.stockDisponible < 0)
            {
                mensaje = "El stock disponible no puede ser negativo.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(obj.activo))
            {
                obj.activo = "Activo";
            }

            return true;
        }

        public bool InsertarProducto(ProductoAplicar obj, out string mensaje)
        {
            if (!ValidarProducto(obj, out mensaje)) return false;

            bool ok = datProductoAplicar.Instancia.InsertarProducto(obj);
            mensaje = ok ? "Producto registrado correctamente." : "No se pudo registrar el producto.";
            return ok;
        }

        public bool EditarProducto(ProductoAplicar obj, out string mensaje)
        {
            if (obj == null || obj.idProducto <= 0)
            {
                mensaje = "Seleccione un producto válido para editar.";
                return false;
            }

            if (!ValidarProducto(obj, out mensaje)) return false;

            bool ok = datProductoAplicar.Instancia.EditarProducto(obj);
            mensaje = ok ? "Producto actualizado correctamente." : "No se pudo actualizar el producto.";
            return ok;
        }

        public bool InhabilitarProducto(int idProducto, out string mensaje)
        {
            if (idProducto <= 0)
            {
                mensaje = "Seleccione un producto válido para inhabilitar.";
                return false;
            }

            bool ok = datProductoAplicar.Instancia.InhabilitarProducto(idProducto);
            mensaje = ok ? "Producto inhabilitado correctamente." : "No se pudo inhabilitar el producto.";
            return ok;
        }
    }
}
