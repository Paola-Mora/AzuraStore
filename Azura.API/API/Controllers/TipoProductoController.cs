using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoProductoController : ControllerBase
    {
        private ITipoProductoFlujo _tipoProductoFlujo;
        private ILogger<TipoProductoController> _logger;

        public TipoProductoController(ITipoProductoFlujo tipoProductoFlujo, ILogger<TipoProductoController> logger)
        {
            _tipoProductoFlujo = tipoProductoFlujo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            try
            {
                var resultado = await _tipoProductoFlujo.Obtener();
                if (!resultado.Any())
                {
                    return NoContent();
                }
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener tipos de producto");
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var resultado = await _tipoProductoFlujo.ObtenerPorId(id);
                if (resultado == null)
                {
                    return NotFound("El tipo de producto no existe");
                }
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener tipo de producto {tipoProductoId}", id);
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] TipoProductoRequest tipoProducto)
        {
            try
            {
                var resultado = await _tipoProductoFlujo.Agregar(tipoProducto);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado }, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar tipo de producto");
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] TipoProductoRequest tipoProducto)
        {
            try
            {
                if (!await VerificarTipoProductoExiste(id))
                {
                    return NotFound("El tipo de producto no existe");
                }
                var resultado = await _tipoProductoFlujo.Editar(id, tipoProducto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar tipo de producto {tipoProductoId}", id);
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar([FromRoute] int id)
        {
            try
            {
                if (!await VerificarTipoProductoExiste(id))
                {
                    return NotFound("El tipo de producto no existe");
                }
                var resultado = await _tipoProductoFlujo.Eliminar(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar tipo de producto {tipoProductoId}", id);
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        private async Task<bool> VerificarTipoProductoExiste(int id)
        {
            var resultado = await _tipoProductoFlujo.ObtenerPorId(id);
            return resultado != null;
        }
    }
}
