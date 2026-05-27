using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface ICarritoFlujo
    {
        Task<IEnumerable<CarritoResponse>> Obtener(int id);
        Task<int> Agregar(CarritoRequest carrito);
        Task<int> Editar(int id, int cantidad);
        Task<int> Eliminar(int id);
        Task<ConfirmarCompraResponse> ConfirmarCompra(ConfirmarCompraRequest compra);
    }
}
