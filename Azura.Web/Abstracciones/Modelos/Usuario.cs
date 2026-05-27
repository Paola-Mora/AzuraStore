using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Abstracciones.Modelos
{
    public class UsuarioBase
    {
        [Required(ErrorMessage = "La propiedad nombre es requerida")]
        [StringLength(20, ErrorMessage = "La propiedad nombre debe tener entre 1 y 20 caracteres", MinimumLength = 1)]
        public string nombre { get; set; }

        [Required(ErrorMessage = "La propiedad primerApellido es requerida")]
        [StringLength(20, ErrorMessage = "La propiedad primerApellido debe tener entre 1 y 20 caracteres", MinimumLength = 1)]
        public string primerApellido { get; set; }

        [Required(ErrorMessage = "La propiedad segundoApellido es requerida")]
        [StringLength(20, ErrorMessage = "La propiedad segundoApellido debe tener entre 1 y 20 caracteres", MinimumLength = 1)]
        public string segundoApellido { get; set; }

        [Required(ErrorMessage = "La propiedad telefono es requerida")]
        [Phone(ErrorMessage = "El formato del teléfono no es válido")]
        [StringLength(15, ErrorMessage = "La propiedad telefono no debe superar los 15 caracteres")]
        public string telefono { get; set; }

        [Required(ErrorMessage = "La propiedad correo es requerida")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        [StringLength(40, ErrorMessage = "La propiedad correo no debe superar los 40 caracteres")]
        public string correo { get; set; }

        [Required(ErrorMessage = "La propiedad direccion es requerida")]
        public string direccion { get; set; }
    }

    public class UsuarioRequest : UsuarioBase
    {
        [Required(ErrorMessage = "La propiedad idTipoUsuario es requerida")]
        public int idTipoUsuario { get; set; }

        [Required(ErrorMessage = "La propiedad idEstado es requerida")]
        public int idEstado { get; set; }

        [Required(ErrorMessage = "La propiedad contraseña es requerida")]
        public string contrasena { get; set; }

        public string? nombreUsuario { get; set; }

        [JsonIgnore]
        public Guid? idUsuarioSeguridad { get; set; }
    }

    public class UsuarioResponse : UsuarioBase
    {
        public int id { get; set; }
        public int idTipoUsuario { get; set; }
        public int idEstado { get; set; }
        public string? tipoUsuario { get; set; }
        public string? estado { get; set; }
        public Guid? idUsuarioSeguridad { get; set; }
        
        [JsonIgnore]
        public string? contrasena { get; set; }
    }
}