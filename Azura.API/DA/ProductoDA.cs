using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DA
{
    public class ProductoDA : IProductoDA
    {
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public ProductoDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<int> Agregar(ProductoRequest producto)
        {
            string query = @"AgregarProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                Descripcion = producto.descripcion,
                Precio = producto.precio,
                Stock = producto.stock,
                IdTipoProducto = producto.idTipoProducto,
                IdEstado = producto.idEstado
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<int> Editar(int id, ProductoRequest producto)
        {
            string query = @"EditarProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id,
                Descripcion = producto.descripcion,
                Precio = producto.precio,
                Stock = producto.stock,
                IdTipoProducto = producto.idTipoProducto,
                IdEstado = producto.idEstado
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<int> Eliminar(int id)
        {
            string query = @"EliminarProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<ProductoResponse> ObtenerPorId(int id)
        {
            string query = @"ObtenerProductoPorId";
            var resultadoConsulta = await _sqlConnection.QueryFirstOrDefaultAsync<ProductoResponse>(query, new
            {
                id = id
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<IEnumerable<ProductoResponse>> Obtener()
        {
            string query = @"ObtenerProductos";
            var resultadoConsulta = await _sqlConnection.QueryAsync<ProductoResponse>(query, 
                commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }
    }
}
