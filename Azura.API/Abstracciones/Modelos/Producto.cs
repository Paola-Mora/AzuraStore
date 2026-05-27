using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Modelos
{
    public class ProductoBase
    {
        [Required(ErrorMessage = "El precio es requerido")]
        [Range(typeof(decimal), "0", "999999", ErrorMessage = "El precio debe estar entre 0 y 999999")]
        public decimal precio { get; set; }

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(200, ErrorMessage = "La descripción debe tener máximo 200 caracteres", MinimumLength = 5)]
        public string descripcion { get; set; }

        [Required(ErrorMessage = "El stock es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int stock { get; set; }
    }

    public class ProductoRequest : ProductoBase
    {
        [Required(ErrorMessage = "El idTipoProducto es requerido")]
        public int idTipoProducto { get; set; }

        [Required(ErrorMessage = "El idEstado es requerido")]
        public int idEstado { get; set; }
    }

    public class ProductoResponse : ProductoBase
    {
        public int id { get; set; }
        public int idTipoProducto { get; set; }
        public int idEstado { get; set; }
        public string? tipoProducto { get; set; }
        public string? estado { get; set; }
    }
}
