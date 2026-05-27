using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface IProductoFlujo
    {
        Task<int> Agregar(ProductoRequest producto);
        Task<int> Editar(int id, ProductoRequest producto);
        Task<int> Eliminar(int id);
        Task<IEnumerable<ProductoResponse>> Obtener();
        Task<ProductoResponse> ObtenerPorId(int id);
    }
}
