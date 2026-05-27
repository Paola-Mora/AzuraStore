using Abstracciones.Interfaces.Flujo;
using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Reglas;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacionController : ControllerBase
    {
        private readonly IAutenticacionFlujo _autenticacionFlujo;

        public AutenticacionController(IAutenticacionFlujo autenticacionFlujo)
        {
            _autenticacionFlujo = autenticacionFlujo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var respuesta = await _autenticacionFlujo.Login(request);
            return Ok(ApiResponse<LoginResponse>.Exito(respuesta));
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] UsuarioRequest request)
        {
            var idGenerado = await _autenticacionFlujo.Registro(request);
            return Ok(ApiResponse<object>.Exito(new { id = idGenerado }, 201));
        }
    }
}
