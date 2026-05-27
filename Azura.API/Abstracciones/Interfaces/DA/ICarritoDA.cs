using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA
{
    public interface ICarritoDA
    {
        Task<IEnumerable<CarritoResponse>> Obtener(int id);
        Task<int> Agregar(CarritoRequest carrito);
        Task<int> Editar(int id, int cantidad);
        Task<int> Eliminar(int id);
        Task<ConfirmarCompraResponse> ConfirmarCompra(int idUsuario, int idEstado);
    }
}
