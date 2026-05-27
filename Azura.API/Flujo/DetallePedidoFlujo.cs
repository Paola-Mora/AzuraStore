using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;

namespace Flujo
{
    public class DetallePedidoFlujo : IDetallePedidoFlujo
    {
        private readonly IDetallePedidoDA _detallePedidoDA;

        public DetallePedidoFlujo(IDetallePedidoDA detallePedidoDA)
        {
            _detallePedidoDA = detallePedidoDA;
        }

        public async Task<int> Agregar(DetallePedidoRequest detalle)
        {
          return await _detallePedidoDA.Agregar(detalle);
        }

        public async Task<IEnumerable<DetallePedidoResponse>> ObtenerPorPedidoId(int idPedido)
        {
            return await _detallePedidoDA.ObtenerPorPedidoId(idPedido);
        }
    }
}
