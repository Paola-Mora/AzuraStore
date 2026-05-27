using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string correoElectronico { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        public string contrasena { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
        public UsuarioResponse Usuario { get; set; }
    }
}
