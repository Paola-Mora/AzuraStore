using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos.Servicios.Seguridad
{
    public class LoginSeguridadRequest
    {
        [Required]
        public string NombreUsuario { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? CorreoElectronico { get; set; }
    }
}