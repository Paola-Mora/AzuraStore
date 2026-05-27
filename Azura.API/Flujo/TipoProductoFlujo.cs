using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.Extensions.Logging;

namespace Flujo
{
    public class TipoProductoFlujo : ITipoProductoFlujo
    {
        private readonly ITipoProductoDA _tipoProductoDA;
        private readonly ILogger<TipoProductoFlujo> _logger;

        public TipoProductoFlujo(ITipoProductoDA tipoProductoDA, ILogger<TipoProductoFlujo> logger)
        {
            _tipoProductoDA = tipoProductoDA;
            _logger = logger;
        }

        public async Task<int> Agregar(TipoProductoRequest tipoProducto)
        {
            try
            {
                _logger.LogInformation("Agregando tipo de producto: {nombre}", tipoProducto.nombre);
                return await _tipoProductoDA.Agregar(tipoProducto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar tipo de producto");
                throw;
            }
        }

        public async Task<int> Editar(int id, TipoProductoRequest tipoProducto)
        {
            try
            {
                _logger.LogInformation("Editando tipo de producto {tipoProductoId}", id);
                return await _tipoProductoDA.Editar(id, tipoProducto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar tipo de producto {tipoProductoId}", id);
                throw;
            }
        }

        public async Task<int> Eliminar(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando tipo de producto {tipoProductoId}", id);
                return await _tipoProductoDA.Eliminar(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar tipo de producto {tipoProductoId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<TipoProductoResponse>> Obtener()
        {
            try
            {
                _logger.LogInformation("Obteniendo todos los tipos de producto");
                return await _tipoProductoDA.Obtener();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener tipos de producto");
                throw;
            }
        }

        public async Task<TipoProductoResponse> ObtenerPorId(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo tipo de producto {tipoProductoId}", id);
                return await _tipoProductoDA.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener tipo de producto {tipoProductoId}", id);
                throw;
            }
        }
    }
}
