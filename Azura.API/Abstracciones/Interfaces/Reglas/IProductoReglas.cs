using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Reglas
{
    public interface IProductoReglas
    {
        Task ValidarProductoNuevo(ProductoRequest producto);
    }
}
