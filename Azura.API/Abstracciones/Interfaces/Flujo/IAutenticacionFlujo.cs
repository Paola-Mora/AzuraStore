using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface IAutenticacionFlujo
    {
        Task<LoginResponse> Login(LoginRequest request);
        Task<int> Registro(UsuarioRequest request);
    }
}
