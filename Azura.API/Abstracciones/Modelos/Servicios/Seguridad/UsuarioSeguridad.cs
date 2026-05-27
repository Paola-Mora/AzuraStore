using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos.Servicios.Seguridad
{
    public class UsuarioSeguridadRequest
    {
        [Required]
        public string NombreUsuario { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [EmailAddress]
        public string CorreoElectronico { get; set; }
    }

    public class UsuarioSeguridadResponse : UsuarioSeguridadRequest
    {
        public Guid Id { get; set; }
    }
}
