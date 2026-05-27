using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    [Route("api/[controller]")]

    public class DetallePedidoController : ControllerBase
    {
        private readonly IDetallePedidoFlujo _detallePedidoFlujo;

        public DetallePedidoController(IDetallePedidoFlujo detallePedidoFlujo)
        {
            _detallePedidoFlujo = detallePedidoFlujo;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] DetallePedidoRequest detallePedido)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                int id = await _detallePedidoFlujo.Agregar(detallePedido);
                return Ok(new { id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
        [HttpGet("{idPedido}")]
        public async Task<IActionResult> ObtenerPorPedidoId(int idPedido)
        {
            try
            {
                var detallePedido = await _detallePedidoFlujo.ObtenerPorPedidoId(idPedido);
                if (!detallePedido.Any())
                {
                    return NotFound();
                }
                return Ok(detallePedido);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }   
    }
}
