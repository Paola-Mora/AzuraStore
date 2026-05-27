using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface ITipoUsuarioFlujo
    {
        Task<IEnumerable<TipoUsuarioResponse>> Obtener();
    }
}
