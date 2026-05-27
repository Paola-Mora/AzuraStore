using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA
{
    public class PedidoDA: IPedidoDA
    {
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public PedidoDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<int> Agregar(PedidoCrearRequest pedido)
        {
            string query = "sp_CrearPedido";

            var resultado = await _sqlConnection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    idUsuario = pedido.idUsuario,
                    idEstado = pedido.idEstadoPedido

                },
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<int> Editar(int id, PedidoEditarRequest pedido)
        {
            string query = "sp_ActualizarPedido";

            var resultado = await _sqlConnection.ExecuteAsync(
                query,
                new
                {
                    id = id,
                    idUsuario = pedido.idUsuario,                  
                    idEstado = pedido.idEstadoPedido,
                   
                },
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<int> Eliminar(int id)
        {
            string query = "sp_EliminarPedido";

            var resultado= await _sqlConnection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    id = id
                },
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<PedidoResponse?> Obtener(int id)
        {
            string query = "sp_ObtenerPedidoPorId";

            var resultado = await _sqlConnection.QueryFirstOrDefaultAsync<PedidoResponse>(
                query,
                new { id = id },
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<IEnumerable<PedidoResponse>> Obtener()
        {
            string query = "sp_ObtenerPedidos";

            var resultado = await _sqlConnection.QueryAsync<PedidoResponse>(
                query,
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<IEnumerable<PedidoResponse>> ObtenerPorUsuario(int idUsuario)
        {
            string query = "sp_ObtenerPedidosPorUsuario";

            var resultado = await _sqlConnection.QueryAsync<PedidoResponse>(
                query,
                new { idUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<int> ObtenerEstadoPedidoPorNombre(string nombre)
        {
            string query = @"
        SELECT id 
        FROM EstadosPedidos 
        WHERE nombre = @nombre";

            var resultado = await _sqlConnection.ExecuteScalarAsync<int>(
                query,
                new { nombre }
            );

            return resultado;
        }
        public async Task<int> Confirmar(int idPedido, int idEstadoConfirmado)
        {
            string query = "sp_ConfirmarPedido";

            var resultado = await _sqlConnection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    idPedido = idPedido,
                    idEstadoConfirmado = idEstadoConfirmado
                },
                commandType: CommandType.StoredProcedure
            );
            return resultado;
        }

        public async Task<bool> CancelarPedido(int idPedido, int idUsuario)
        {
            string query = "CancelarPedido";
            var result = await _sqlConnection.ExecuteScalarAsync<int?>(query, new 
            { 
                idPedido = idPedido, 
                idUsuario = idUsuario 
            }, commandType: CommandType.StoredProcedure);

            return result.HasValue && result.Value == 1;
        }

    }
}
