using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.Extensions.Logging;

namespace Flujo
{
    public class CarritoFlujo : ICarritoFlujo
    {
        private readonly ICarritoDA _carritoDA;
        private readonly ILogger<CarritoFlujo> _logger;

        public CarritoFlujo(ICarritoDA carritoDA, ILogger<CarritoFlujo> logger)
        {
            _carritoDA = carritoDA;
            _logger = logger;
        }

        public async Task<int> Agregar(CarritoRequest carrito)
        {
            try
            {
                _logger.LogInformation("Agregando producto {productId} al carrito del usuario {userId}", 
                    carrito.idProducto, carrito.idUsuario);
                return await _carritoDA.Agregar(carrito);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar producto al carrito");
                throw;
            }
        }

        public async Task<int> Editar(int id, int cantidad)
        {
            try
            {
                _logger.LogInformation("Editando cantidad a {cantidad} en carrito {carritoId}", cantidad, id);
                return await _carritoDA.Editar(id, cantidad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar carrito");
                throw;
            }
        }

        public async Task<int> Eliminar(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando producto del carrito {carritoId}", id);
                return await _carritoDA.Eliminar(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar del carrito");
                throw;
            }
        }

        public async Task<IEnumerable<CarritoResponse>> Obtener(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo carrito del usuario {userId}", id);
                return await _carritoDA.Obtener(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carrito del usuario");
                throw;
            }
        }

        public async Task<ConfirmarCompraResponse> ConfirmarCompra(ConfirmarCompraRequest compra)
        {
            try
            {
                _logger.LogInformation("Confirmando compra para usuario {userId} con estado {estado}", 
                    compra.idUsuario, compra.idEstado);
                return await _carritoDA.ConfirmarCompra(compra.idUsuario, compra.idEstado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al confirmar compra para usuario {userId}", compra.idUsuario);
                throw;
            }
        }
    }
}
