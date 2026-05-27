using Abstracciones.Interfaces.DA;
using Abstracciones.Interfaces.Flujo;
using Abstracciones.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flujo
{
    public class PedidoFlujo : IPedidoFlujo
    {
        private readonly IPedidoDA _pedidoDA;

        public PedidoFlujo(IPedidoDA pedidoDA)
        {
            _pedidoDA = pedidoDA;
        }

        public async Task<int> Agregar(PedidoCrearRequest pedido)
        {
            return await _pedidoDA.Agregar(pedido);
        }

        public async Task<int> Editar(int id, PedidoEditarRequest pedido)
        {
            var pedidoExistente = await _pedidoDA.Obtener(id);

            if (pedidoExistente == null)
                return 0;

            return await _pedidoDA.Editar(id, pedido);
        }

        public async Task<int> Eliminar(int id)
        {
            var pedidoExistente = await _pedidoDA.Obtener(id);

            if (pedidoExistente == null)
                return 0;

            return await _pedidoDA.Eliminar(id);
        }

        public async Task<PedidoResponse?> Obtener(int id)
        {
            return await _pedidoDA.Obtener(id);
        }

        public async Task<IEnumerable<PedidoResponse>> Obtener()
        {
            return await _pedidoDA.Obtener();
        }

        public async Task<IEnumerable<PedidoResponse>> ObtenerPorUsuario(int idUsuario)
        {
            return await _pedidoDA.ObtenerPorUsuario(idUsuario);
        }
        public async Task<int> Confirmar(int idPedido)
        {
            var pedidoExistente = await _pedidoDA.Obtener(idPedido);

            if (pedidoExistente == null)
                return 0;

            int idEstadoCarrito = await _pedidoDA.ObtenerEstadoPedidoPorNombre("Carrito");

            if (pedidoExistente.idEstadoPedido != idEstadoCarrito)
                return 0;

            int idEstadoConfirmado = await _pedidoDA.ObtenerEstadoPedidoPorNombre("Confirmado");

            return await _pedidoDA.Confirmar(idPedido, idEstadoConfirmado);
        }

        public async Task<bool> CancelarPedido(int idPedido, int idUsuario)
        {
            return await _pedidoDA.CancelarPedido(idPedido, idUsuario);
        }
    }
}

