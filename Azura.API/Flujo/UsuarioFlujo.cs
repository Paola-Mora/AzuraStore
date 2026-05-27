using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;

namespace Flujo
{
    public class UsuarioFlujo : IUsuarioFlujo
    {
        private readonly IUsuarioDA _usuarioDA;

        public UsuarioFlujo(IUsuarioDA usuarioDA)
        {
            _usuarioDA = usuarioDA;
        }

        public async Task<int> Agregar(UsuarioRequest usuario)
        {
            return await _usuarioDA.Agregar(usuario);
        }

        public async Task<int> Editar(int id, UsuarioRequest usuario)
        {
            return await _usuarioDA.Editar(id, usuario);
        }

        public async Task<int> Eliminar(int id)
        {
            return await _usuarioDA.Eliminar(id);
        }

        public async Task<IEnumerable<UsuarioResponse>> Obtener()
        {
            return await _usuarioDA.Obtener();
        }

        public async Task<UsuarioResponse> Obtener(int id)
        {
            return await _usuarioDA.Obtener(id);
        }

        public async Task<UsuarioResponse> ObtenerPorCorreo(string correo)
        {
            return await _usuarioDA.ObtenerPorCorreo(correo);
        }
    }
}
