using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Modelos
{
    public class TipoProductoBase
    {
        [Required(ErrorMessage = "El nombre del tipo de producto es requerido")]
        [StringLength(255, ErrorMessage = "El nombre debe tener máximo 255 caracteres", MinimumLength = 1)]
        public string nombre { get; set; }
    }

    public class TipoProductoRequest : TipoProductoBase
    {
    }

    public class TipoProductoResponse : TipoProductoBase
    {
        public int id { get; set; }
    }
}
