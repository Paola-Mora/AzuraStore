using Microsoft.AspNetCore.Mvc;

namespace Abstracciones.Interfaces.API
{
    public interface ITipoUsuarioController
    {
        Task<IActionResult> Obtener();
    }
}
