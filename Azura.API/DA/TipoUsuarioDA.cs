using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DA
{
    public class TipoUsuarioDA: ITipoUsuarioDA
    {
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public TipoUsuarioDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        public async Task<IEnumerable<TipoUsuarioResponse>> Obtener()
        {
            string query = @"ObtenerTiposUsuario";
            var resultadoConsulta = await _sqlConnection.QueryAsync<TipoUsuarioResponse>(query);

            return resultadoConsulta;
        }
    }
}
