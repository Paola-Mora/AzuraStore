using Abstracciones.Interfaces.Flujo;
using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Reglas;

namespace Flujo
{
    public class AutenticacionFlujo : IAutenticacionFlujo
    {
        private readonly IUsuarioDA _usuarioDA;
        private readonly IConfiguracion _configuracion;

        public AutenticacionFlujo(IUsuarioDA usuarioDA, IConfiguracion configuracion)
        {
            _usuarioDA = usuarioDA;
            _configuracion = configuracion;
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var usuario = await _usuarioDA.ObtenerPorCorreo(request.correoElectronico);

            if (usuario == null)
                throw new Exception("Credenciales incorrectas");

            var hashContrasena = Autenticacion.GenerarSHA256(request.contrasena);

            if (usuario.contrasena != hashContrasena)
                throw new Exception("Credenciales incorrectas");

            var token = GenerarTokenJWT(usuario);

            return new LoginResponse { Token = token, Usuario = usuario };
        }

        public async Task<int> Registro(UsuarioRequest request)
        {
            var existe = await _usuarioDA.ObtenerPorCorreo(request.correo);
            if (existe != null)
                throw new Exception("El correo ya está registrado");

            // Generar UUID si no viene
            if (request.idUsuarioSeguridad == null || request.idUsuarioSeguridad == Guid.Empty)
            {
                request.idUsuarioSeguridad = Guid.NewGuid();
            }

            // Estado "Activo" por defecto (Id=1)
            if (request.idEstado == 0) request.idEstado = 1; 

            // Tipo "Cliente" por defecto (Id=2)
            if (request.idTipoUsuario == 0) request.idTipoUsuario = 2;

            // Hash de la contraseña
            request.contrasena = Autenticacion.GenerarSHA256(request.contrasena);

            return await _usuarioDA.Agregar(request);
        }

        private string GenerarTokenJWT(UsuarioResponse usuario)
        {
            var keyConfig = _configuracion.ObtenerValor("Token:key");
            var issuer = _configuracion.ObtenerValor("Token:Issuer");
            var audience = _configuracion.ObtenerValor("Token:Audience");
            var expMinutes = int.Parse(_configuracion.ObtenerValor("Token:Expires"));

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyConfig));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.id.ToString()),
                new Claim(ClaimTypes.Email, usuario.correo),
                new Claim(ClaimTypes.Name, $"{usuario.nombre} {usuario.primerApellido}"),
                new Claim(ClaimTypes.Role, usuario.tipoUsuario ?? "Cliente")
            };

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.Now.AddMinutes(expMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
