using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface IDetallePedidoFlujo
    {
        Task<int> Agregar(DetallePedidoRequest detalle);
            Task<IEnumerable<DetallePedidoResponse>> ObtenerPorPedidoId(int idPedido);
    }
}
