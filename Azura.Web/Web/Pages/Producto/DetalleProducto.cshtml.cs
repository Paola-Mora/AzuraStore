using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Producto
{
    [Authorize(Roles = "Administrador")]
    public class DetalleProductoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductoResponse Producto { get; set; } = new();

        public DetalleProductoModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerProducto");
                var cliente = _httpClientFactory.CreateClient("api");
                var respuesta = await cliente.GetAsync(string.Format(endpoint, id));

                if (!respuesta.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var contenido = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                Producto = JsonSerializer.Deserialize<ProductoResponse>(contenido, opciones) ?? new ProductoResponse();

                if (Producto.id == 0)
                {
                    return NotFound();
                }

                return Page();
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
