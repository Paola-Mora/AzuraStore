using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface IUsuarioFlujo
    {
        Task<IEnumerable<UsuarioResponse>> Obtener();

        Task<UsuarioResponse> Obtener(int id);

        Task<int> Agregar(UsuarioRequest usuario);

        Task<int> Editar(int id, UsuarioRequest usuario);

        Task<int> Eliminar(int id);
        Task<UsuarioResponse> ObtenerPorCorreo(string correo);
    }
}
