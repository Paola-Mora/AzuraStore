using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA
{
    public interface IDetallePedidoDA
    {
        Task<int> Agregar(DetallePedidoRequest detalle);
        Task<IEnumerable<DetallePedidoResponse>> ObtenerPorPedidoId(int idPedido);
    }
}
