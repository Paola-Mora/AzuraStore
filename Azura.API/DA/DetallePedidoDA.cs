using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DA
{
    public class DetallePedidoDA: IDetallePedidoDA
    {
        private readonly IRepositorioDapper _repositorioDapper;
        private readonly SqlConnection _sqlConnection;

        public DetallePedidoDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<int> Agregar(DetallePedidoRequest detalle)
        {
           string query = "AgregarDetallePedido";
            var resultadoQuery = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                idPedido = detalle.idPedido,
                idProducto = detalle.idProducto,
                cantidad = detalle.cantidad
                
            });
            return resultadoQuery;
        }

        public async Task<IEnumerable<DetallePedidoResponse>> ObtenerPorPedidoId(int idPedido)
        {
            string query = "ObtenerDetallePedido";
            var resultadoQuery = await _sqlConnection.QueryAsync<DetallePedidoResponse>(query, new 
            { idPedido = idPedido },
            commandType: System.Data.CommandType.StoredProcedure);
            return resultadoQuery;
        }
    }
}
