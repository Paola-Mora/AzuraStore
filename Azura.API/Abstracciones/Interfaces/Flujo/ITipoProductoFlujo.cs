using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo
{
    public interface ITipoProductoFlujo
    {
        Task<int> Agregar(TipoProductoRequest tipoProducto);
        Task<int> Editar(int id, TipoProductoRequest tipoProducto);
        Task<int> Eliminar(int id);
        Task<IEnumerable<TipoProductoResponse>> Obtener();
        Task<TipoProductoResponse> ObtenerPorId(int id);
    }
}
