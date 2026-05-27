using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DA
{
    public class CarritoDA : ICarritoDA
    {
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public CarritoDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<int> Agregar(CarritoRequest carrito)
        {
            string query = @"AgregarAlCarrito";

            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                idUsuario = carrito.idUsuario,
                idProducto = carrito.idProducto,
                cantidad = carrito.cantidad
            },
            commandType: CommandType.StoredProcedure);

            return resultadoConsulta;
        }

        public async Task<int> Editar(int id, int cantidad)
        {
            string query = @"EditarCarrito";
            var resultadoConsulta = await _sqlConnection.ExecuteAsync(query, new
            {
                id = id,
                cantidad = cantidad
            },
            commandType: CommandType.StoredProcedure);

            return resultadoConsulta;
        }

        public async Task<int> Eliminar(int id)
        {
            string query = @"EliminarDelCarrito";

            var resultadoConsulta = await _sqlConnection.ExecuteAsync(query, new
            {
                id = id
            },
            commandType: CommandType.StoredProcedure);

            return resultadoConsulta;
        }

        public async Task<IEnumerable<CarritoResponse>> Obtener(int id)
        {
            string query = @"ObtenerCarritoPorUsuario";
            var resultadoConsulta = await _sqlConnection.QueryAsync<CarritoResponse>(query,
                new { idUsuario = id },
                commandType: CommandType.StoredProcedure);

            return resultadoConsulta;
        }

        public async Task<ConfirmarCompraResponse> ConfirmarCompra(int idUsuario, int idEstado)
        {
            string query = @"ConfirmarCompraYCrearPedido";

            var result = await _sqlConnection.QueryFirstOrDefaultAsync<ConfirmarCompraResponse>(query,
                new { idUsuario = idUsuario, idEstado = idEstado },
                commandType: CommandType.StoredProcedure);

            return result ?? new ConfirmarCompraResponse
            {
                idPedido = 0,
                total = 0,
                idEstado = idEstado
            };
        }
    }
}
