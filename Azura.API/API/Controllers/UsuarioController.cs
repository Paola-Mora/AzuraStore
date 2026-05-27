using Abstracciones.Interfaces.API;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase, IUsuarioController
    {
        private readonly IUsuarioFlujo _usuarioFlujo;

        public UsuarioController(IUsuarioFlujo usuarioFlujo)
        {
            _usuarioFlujo = usuarioFlujo;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] UsuarioRequest usuario)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse.Falla("Datos inválidos"));

            var resultado = await _usuarioFlujo.Agregar(usuario);
            return CreatedAtAction(nameof(Obtener), new { id = resultado }, ApiResponse<int>.Exito(resultado, 201));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar([FromRoute] int id, [FromBody] UsuarioRequest usuario)
        {
            if (!ModelState.IsValid) return BadRequest(ApiResponse.Falla("Datos inválidos"));

            var resultado = await _usuarioFlujo.Editar(id, usuario);
            return Ok(ApiResponse<int>.Exito(resultado));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar([FromRoute] int id)
        {
            var resultado = await _usuarioFlujo.Eliminar(id);
            return Ok(ApiResponse<int>.Exito(resultado));
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var resultado = await _usuarioFlujo.Obtener();
            return Ok(ApiResponse<IEnumerable<UsuarioResponse>>.Exito(resultado));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener([FromRoute] int id)
        {
            var resultado = await _usuarioFlujo.Obtener(id);
            if (resultado == null)
            {
                return NotFound(ApiResponse.Falla("El usuario no existe", 404));
            }
            return Ok(ApiResponse<UsuarioResponse>.Exito(resultado));
        }
    }
}
