using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace Abstracciones.Interfaces.API
{
    public interface ICarritoController
    {

        Task<IActionResult> Obtener(int idUsuario);

        Task<IActionResult> Agregar(CarritoRequest carrito);
            
        Task<IActionResult> Editar(int idCarrito, CarritoRequest carrito);
        Task<IActionResult> Eliminar(int idUsuario);
    }
}
