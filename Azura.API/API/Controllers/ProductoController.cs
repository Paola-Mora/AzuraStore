using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private IProductoFlujo _productoFlujo;
        private ILogger<ProductoController> _logger;

        public ProductoController(IProductoFlujo productoFlujo, ILogger<ProductoController> logger)
        {
            _productoFlujo = productoFlujo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var resultado = await _productoFlujo.Obtener();
            return Ok(ApiResponse<IEnumerable<ProductoResponse>>.Exito(resultado));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var resultado = await _productoFlujo.ObtenerPorId(id);
            if (resultado == null)
            {
                return NotFound(ApiResponse.Falla("El producto no existe", 404));
            }
            return Ok(ApiResponse<ProductoResponse>.Exito(resultado));
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ProductoRequest producto)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse.Falla("Datos inválidos"));

            var resultado = await _productoFlujo.Agregar(producto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado }, ApiResponse<object>.Exito(new { id = resultado }, 201));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] ProductoRequest producto)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse.Falla("Datos inválidos"));

            var resultado = await _productoFlujo.Editar(id, producto);
            return Ok(ApiResponse<int>.Exito(resultado));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar([FromRoute] int id)
        {
            await _productoFlujo.Eliminar(id);
            return Ok(ApiResponse.Exito(200));
        }
    }
}
