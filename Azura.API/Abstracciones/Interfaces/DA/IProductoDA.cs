using Abstracciones.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Interfaces.DA
{
    public interface IProductoDA
    {
        Task<int> Agregar(ProductoRequest producto);
        Task<int> Editar(int id, ProductoRequest producto);
        Task<int> Eliminar(int id);
        Task<IEnumerable<ProductoResponse>> Obtener();
        Task<ProductoResponse> ObtenerPorId(int id);
    }
}
