using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos
{
    public class ConfirmarCompraRequest
    {
        [Required(ErrorMessage = "El idUsuario es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El idUsuario debe ser mayor que 0")]
        public int idUsuario { get; set; }

        [Required(ErrorMessage = "El idEstado es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El idEstado debe ser mayor que 0")]
        public int idEstado { get; set; }
    }

    public class ConfirmarCompraResponse
    {
        public int idPedido { get; set; }
        public decimal total { get; set; }
        public int idEstado { get; set; }
    }
}