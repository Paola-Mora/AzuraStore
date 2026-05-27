using Abstracciones.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracciones.Interfaces.DA
{
    public interface ITipoProductoDA
    {
        Task<int> Agregar(TipoProductoRequest tipoProducto);
        Task<int> Editar(int id, TipoProductoRequest tipoProducto);
        Task<int> Eliminar(int id);
        Task<IEnumerable<TipoProductoResponse>> Obtener();
        Task<TipoProductoResponse> ObtenerPorId(int id);
    }
}

