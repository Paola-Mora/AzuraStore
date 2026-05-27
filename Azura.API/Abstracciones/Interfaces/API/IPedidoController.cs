using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Interfaces.API
{
    public interface IPedidoController
    {
        Task<IActionResult> Obtener();
        Task<IActionResult> Obtener(int id);
        Task<IActionResult> Agregar(PedidoCrearRequest pedido);
        Task<IActionResult> Editar(int id, PedidoEditarRequest pedido);
        Task<IActionResult> Confirmar(int id);
        Task<IActionResult> Eliminar(int id);
    }
}
