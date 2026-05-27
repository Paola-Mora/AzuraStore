using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;

namespace Reglas
{
    public class ProductoReglas : IProductoReglas
    {
        private readonly ITipoProductoDA _tipoProductoDA;
        // Podríamos inyectar una interfaz para estados si existiera, o validarlo contra la DB.
        
        public ProductoReglas(ITipoProductoDA tipoProductoDA)
        {
            _tipoProductoDA = tipoProductoDA;
        }

        public async Task ValidarProductoNuevo(ProductoRequest producto)
        {
            // Regla: El precio no puede ser 0 para productos nuevos (ejemplo)
            if (producto.precio <= 0)
                throw new Exception("El precio debe ser mayor a 0.");

            // Regla: Validar que el tipo de producto exista
            var tipoExiste = await _tipoProductoDA.ObtenerPorId(producto.idTipoProducto);
            if (tipoExiste == null)
                throw new Exception($"El tipo de producto con ID {producto.idTipoProducto} no existe.");

            // Regla: Validar stock inicial
            if (producto.stock < 0)
                throw new Exception("El stock inicial no puede ser negativo.");
        }
    }
}
