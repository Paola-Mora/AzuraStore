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
    public class PedidoController : ControllerBase, IPedidoController
    {
        private IPedidoFlujo _pedidoFlujo;
        private ILogger<PedidoController> _logger;

        public PedidoController(IPedidoFlujo pedidoFlujo, ILogger<PedidoController> logger)
        {
            _pedidoFlujo = pedidoFlujo;
            _logger = logger;
        }

        [HttpPost]
        
        
        public async Task<IActionResult> Agregar([FromBody] PedidoCrearRequest pedido)
            {
            var resultado = await _pedidoFlujo.Agregar(pedido);

            return Ok(new { mensaje = "Pedido creado correctamente" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] PedidoEditarRequest pedido)
        {
            var resultado = await _pedidoFlujo.Editar(id, pedido);

            if (resultado > 0)
                return NoContent();

            return Ok(new { mensaje = "Pedido actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _pedidoFlujo.Eliminar(id);
            if (resultado > 0)
            {
                return NoContent();
            }
            return Ok(new { mensaje = "Carrito Eliminado correctamente" });
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var resultado = await _pedidoFlujo.Obtener();
            return Ok(resultado);
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> ObtenerPorUsuario(int idUsuario)
        {
            var resultado = await _pedidoFlujo.ObtenerPorUsuario(idUsuario);
            return Ok(resultado);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var resultado = await _pedidoFlujo.Obtener(id);
            if (resultado != null)
            {
                return Ok(resultado);
            }
            return NotFound();
        }
        [HttpPost("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            var resultado = await _pedidoFlujo.Confirmar(id);

            return Ok(new
            {
                mensaje = "Pedido confirmado correctamente.",
                idPedido = resultado
            });
        }

        [HttpPut("{id}/cancelar/usuario/{idUsuario}")]
        public async Task<IActionResult> CancelarPedido(int id, int idUsuario)
        {
            try
            {
                var resultado = await _pedidoFlujo.CancelarPedido(id, idUsuario);
                if (resultado)
                    return Ok(new { mensaje = "Pedido cancelado correctamente" });
                return BadRequest(new { mensaje = "No se pudo cancelar el pedido" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
