using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;

namespace Flujo
{
    public class TipoUsuarioFlujo : ITipoUsuarioFlujo
    {
        private ITipoUsuarioDA _tipoUsuarioDA;

        public TipoUsuarioFlujo(ITipoUsuarioDA tipoUsuarioDA)
        {
            _tipoUsuarioDA = tipoUsuarioDA;
        }

        public async Task<IEnumerable<TipoUsuarioResponse>> Obtener()
        {
            return await _tipoUsuarioDA.Obtener();
        }
    }
}
