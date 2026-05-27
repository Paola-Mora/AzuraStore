using Abstracciones.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Interfaces.DA
{
    public interface IPedidoDA
    {
        Task<IEnumerable<PedidoResponse>> Obtener();
        Task<PedidoResponse?> Obtener(int id);
        Task<IEnumerable<PedidoResponse>> ObtenerPorUsuario(int idUsuario);
        Task<int> Agregar(PedidoCrearRequest pedido);
        Task<int> Editar(int id, PedidoEditarRequest pedido);
        Task<int> Eliminar(int id);
        Task<int> Confirmar(int idPedido, int idEstadoConfirmado);
        Task<bool> CancelarPedido(int idPedido, int idUsuario);
        Task<int> ObtenerEstadoPedidoPorNombre(string nombre);
    }
}
