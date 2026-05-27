using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos
{
    public class CarritoBase
    {
        [Required(ErrorMessage = "El IdUsuario es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El IdUsuario debe ser un valor válido")]
        public int idUsuario { get; set; }
        [Required(ErrorMessage = "El IdProducto es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El IdProducto debe ser un valor válido")]
        public int idProducto { get; set; }
        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int cantidad { get; set; }
    }

    public class CarritoRequest : CarritoBase
    {

    }

    public class CarritoResponse : CarritoBase 
    {
        public int id { get; set; }
        public string? tipoProducto { get; set; }
        public string? descripcion { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal subtotal { get; set; }
    }
}