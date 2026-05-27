using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace Abstracciones.Interfaces.API
{
    public interface IUsuarioController
    {
        Task<IActionResult> Obtener();

        Task<IActionResult> Obtener(int id);

        Task<IActionResult> Agregar(UsuarioRequest usuario);

        Task<IActionResult> Editar(int id, UsuarioRequest usuario);

        Task<IActionResult> Eliminar(int id);
    }
}
