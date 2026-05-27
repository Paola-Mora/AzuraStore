using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.Extensions.Logging;

namespace Flujo
{
    public class ProductoFlujo : IProductoFlujo
    {
        private readonly IProductoDA _productoDA;
        private readonly IProductoReglas _productoReglas;
        private readonly ILogger<ProductoFlujo> _logger;

        public ProductoFlujo(IProductoDA productoDA, IProductoReglas productoReglas, ILogger<ProductoFlujo> logger)
        {
            _productoDA = productoDA;
            _productoReglas = productoReglas;
            _logger = logger;
        }

        public async Task<int> Agregar(ProductoRequest producto)
        {
            await _productoReglas.ValidarProductoNuevo(producto);
            _logger.LogInformation("Agregando producto: {descripcion}", producto.descripcion);
            return await _productoDA.Agregar(producto);
        }

        public async Task<int> Editar(int id, ProductoRequest producto)
        {
            _logger.LogInformation("Editando producto {productId}", id);
            return await _productoDA.Editar(id, producto);
        }

        public async Task<int> Eliminar(int id)
        {
            _logger.LogInformation("Eliminando producto {productId}", id);
            return await _productoDA.Eliminar(id);
        }

        public async Task<IEnumerable<ProductoResponse>> Obtener()
        {
            _logger.LogInformation("Obteniendo todos los productos");
            return await _productoDA.Obtener();
        }

        public async Task<ProductoResponse> ObtenerPorId(int id)
        {
            _logger.LogInformation("Obteniendo producto {productId}", id);
            return await _productoDA.ObtenerPorId(id);
        }
    }
}
