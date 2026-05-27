using Abstracciones.Interfaces.DA;
using Abstracciones.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DA
{
    public class UsuarioDA: IUsuarioDA
    {     
        private IRepositorioDapper _repositorioDapper;
        private SqlConnection _sqlConnection;

        public UsuarioDA(IRepositorioDapper repositorioDapper)
        {
            _repositorioDapper = repositorioDapper;
            _sqlConnection = _repositorioDapper.ObtenerRepositorio();
        }

        #region Operaciones
            
        public async Task<int> Agregar(UsuarioRequest usuario)
        {
            string query = @"AgregarUsuario";

            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                nombre = usuario.nombre,
                primerApellido = usuario.primerApellido,
                segundoApellido = usuario.segundoApellido,
                telefono = usuario.telefono,
                correo = usuario.correo,
                direccion = usuario.direccion,
                idTipoUsuario = usuario.idTipoUsuario,
                idEstado = usuario.idEstado,
                idUsuarioSeguridad = usuario.idUsuarioSeguridad,
                contrasena = usuario.contrasena
            }, commandType: System.Data.CommandType.StoredProcedure);

            return resultadoConsulta;
        }

        public async Task<int> Editar(int id, UsuarioRequest usuario)
        {
            await VerificarUsuarioExiste(id);

            string query = @"EditarUsuario";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id,
                nombre = usuario.nombre,
                primerApellido = usuario.primerApellido,
                segundoApellido = usuario.segundoApellido,
                telefono = usuario.telefono,
                correo = usuario.correo,
                direccion = usuario.direccion,
                idTipoUsuario = usuario.idTipoUsuario,
                idEstado = usuario.idEstado
            });
            return resultadoConsulta;
        }

        public async Task<int> Eliminar(int id)
        {
            await VerificarUsuarioExiste(id);

            string query = @"EliminarUsuario";
            var resultadoConsulta = await _sqlConnection.ExecuteScalarAsync<int>(query, new
            {
                id = id
            });
            return resultadoConsulta;
        }

        public async Task<IEnumerable<UsuarioResponse>> Obtener()
        {
            string query = @"ObtenerUsuarios";
            var resultadoConsulta = await _sqlConnection.QueryAsync<UsuarioResponse>(query);

            return resultadoConsulta;
        }

        public async Task<UsuarioResponse> Obtener(int id)
        {
            string query = @"ObtenerUsuario";
            var resultadoConsulta = await _sqlConnection.QueryAsync<UsuarioResponse>(query,
                new { id = id });

            return resultadoConsulta.FirstOrDefault();
        }

        public async Task<UsuarioResponse> ObtenerPorCorreo(string correo)
        {
            string query = @"ObtenerUsuarioPorCorreo";

            var lista = await _sqlConnection.QueryAsync<UsuarioResponse>(
                query,
                new { correo = correo });
;
            return lista.FirstOrDefault();
        }

        #endregion

        #region Helpers
        private async Task VerificarUsuarioExiste(int id)
        {
            UsuarioResponse? resultadoConsultaUsuario = await Obtener(id);

            if (resultadoConsultaUsuario == null)
            {
                throw new Exception("No se encontró el usuario");
            }
        }
        #endregion       
    }
}
