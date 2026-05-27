using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Modelos
{
    public class PedidoCrearRequest
    {
        [Required(ErrorMessage = "El idUsuario es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El idUsuario debe ser mayor a 0.")]
        public int idUsuario { get; set; }

        [Required(ErrorMessage = "El idEstadoPedido es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El idEstadoPedido debe ser mayor a 0.")]
        public int idEstadoPedido { get; set; }
        
    }

    public class PedidoEditarRequest: PedidoCrearRequest
    {
                 
    }

    public class PedidoResponse
    {
        public int id { get; set; }
        public DateTime fecha { get; set; }
        public decimal total { get; set; }
        public int idUsuario { get; set; }

        public int idEstado { get; set; }
        public int idEstadoPedido { get; set; }

        public string? estado { get; set; } 
        public string? estadoPedido { get; set; }
        public string? NombreUsuario { get; set; }
    }
    public class PedidoConfirmarRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int idEstadoConfirmado { get; set; }
    }
}
