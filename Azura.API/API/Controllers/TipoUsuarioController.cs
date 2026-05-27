using Abstracciones.Interfaces.API;
using Abstracciones.Interfaces.Flujo;
using Flujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoUsuarioController : ControllerBase, ITipoUsuarioController
    {
        private ITipoUsuarioFlujo _tipoUsuarioFlujo;
        private ILogger<TipoUsuarioController> _logger;

        public TipoUsuarioController(ITipoUsuarioFlujo tipoUsuarioFlujo, ILogger<TipoUsuarioController> logger)
        {
            _tipoUsuarioFlujo = tipoUsuarioFlujo;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            try
            {
                var resultado = await _tipoUsuarioFlujo.Obtener();

                if (!resultado.Any())
                {
                    return NoContent();
                }

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los tipos de usuario");
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
