using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Producto
{
    [Authorize(Roles = "Administrador")]
    public class EliminarProductoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public ProductoResponse item { get; set; } = new ProductoResponse();

        public EliminarProductoModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (id == 0)
                return NotFound();

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.GetAsync(string.Format(endpoint, id));

                if (respuesta.IsSuccessStatusCode)
                {
                    var resultado = await respuesta.Content.ReadAsStringAsync();

                    var opciones = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    item = JsonSerializer.Deserialize<ProductoResponse>(resultado, opciones)
                           ?? new ProductoResponse();
                }
            }
            catch
            {
                item = new ProductoResponse();
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (item.id == 0)
                return NotFound();

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EliminarProducto");
                var cliente = _httpClientFactory.CreateClient("api");
                var solicitud = new HttpRequestMessage(HttpMethod.Delete, string.Format(endpoint, item.id));

                var respuesta = await cliente.SendAsync(solicitud);

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToPage("./Index", new { eliminado = true });
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error al eliminar el producto: {respuesta.StatusCode}");
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return Page();
            }
        }
    }
}
