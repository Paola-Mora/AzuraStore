using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DA
{
    public class TipoProductoDA : ITipoProductoDA
    {
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public TipoProductoDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<int> Agregar(TipoProductoRequest tipoProducto)
        {
            string query = @"AgregarTipoProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                nombre = tipoProducto.nombre
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<int> Editar(int id, TipoProductoRequest tipoProducto)
        {
            string query = @"EditarTipoProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id,
                nombre = tipoProducto.nombre
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<int> Eliminar(int id)
        {
            string query = @"EliminarTipoProducto";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id
            }, commandType: CommandType.StoredProcedure);
            return resultadoConsulta;
        }

        public async Task<TipoProductoResponse> ObtenerPorId(int id)
        {
            string query = @"ObtenerTipoProductoPorId";
            var resultadoConsulta = await _sqlConnection.QueryFirstOrDefaultAsync<TipoProductoResponse>(query, new
            {
                id = id
            }, commandType: CommandType.StoredProcedure);

            // Mapear el campo tipoProducto a nombre si es necesario
            if (resultadoConsulta != null)
            {
                var result = await _sqlConnection.QueryFirstOrDefaultAsync<dynamic>(query, new
                {
                    id = id
                }, commandType: CommandType.StoredProcedure);
                
                if (result != null)
                {
                    resultadoConsulta.nombre = result.tipoProducto;
                }
            }

            return resultadoConsulta;
        }

        public async Task<IEnumerable<TipoProductoResponse>> Obtener()
        {
            string query = @"ObtenerTiposProducto";
            var resultadoConsulta = await _sqlConnection.QueryAsync<dynamic>(query, 
                commandType: CommandType.StoredProcedure);

            // Mapear tipoProducto a nombre
            var resultado = resultadoConsulta.Select(r => new TipoProductoResponse
            {
                id = r.id,
                nombre = r.tipoProducto
            }).ToList();

            return resultado;
        }
    }
}
