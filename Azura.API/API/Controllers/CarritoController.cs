using Abstracciones.Interfaces.API;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using DA;
using Flujo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarritoController : ControllerBase, ICarritoController
    {
        
        private ICarritoFlujo _carritoFlujo;
        private ILogger<CarritoController> _logger;

        public CarritoController(ICarritoFlujo carritoFlujo, ILogger<CarritoController> logger)
        {
            _carritoFlujo = carritoFlujo;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] CarritoRequest carrito)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var resultado = await _carritoFlujo.Agregar(carrito);
                return CreatedAtAction(nameof(Obtener), new { idUsuario = carrito.idUsuario }, carrito);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar al carrito");
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{idCarrito}")]
        public async Task<IActionResult> Editar([FromRoute]int idCarrito, [FromBody] CarritoRequest carrito)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var resultado = await _carritoFlujo.Editar(idCarrito, carrito.cantidad);
            if (resultado == 0)
            {
                return NotFound(new { mensaje = "No se encontró el carrito con ID {idCarrito}" });
            }
            return Ok(new { mensaje = "Carrito actualizado correctamente" });
        }

        [HttpDelete("{idUsuario}")]
        public async Task<IActionResult> Eliminar([FromRoute] int idUsuario)
        {
            try
            {
                await _carritoFlujo.Eliminar(idUsuario);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar del carrito");
                return BadRequest(new { mensaje = ex.Message });
            }

        }

        [HttpGet("{idUsuario}")]
        public async Task<IActionResult> Obtener([FromRoute] int idUsuario)
        {
            try
            {
                var resultado = await _carritoFlujo.Obtener(idUsuario);
                if (resultado == null || !resultado.Any())
                {
                    return NotFound(new { mensaje = "No se encontraron productos en el carrito para este usuario" });
                }
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carrito");
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("Confirmarcompra")]
        public async Task<IActionResult> ConfirmarCompra([FromBody] ConfirmarCompraRequest compra)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var resultado = await _carritoFlujo.ConfirmarCompra(compra);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al confirmar compra");
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}