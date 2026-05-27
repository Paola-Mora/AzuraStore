using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Carrito
{
    [Authorize]
    public class EliminarCarritoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        [BindProperty]
        public CarritoResponse item { get; set; } = new CarritoResponse();
        public EliminarCarritoModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }
        public async Task<IActionResult> OnGet(int id)
        {
            if (id == 0)
                return NotFound();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerCarritoPorId");

            var cliente = new HttpClient();
            var respuesta = await cliente.GetAsync(string.Format(endpoint, id));

            if (respuesta.IsSuccessStatusCode)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();

                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                item = JsonSerializer.Deserialize<CarritoResponse>(resultado, opciones)
                       ?? new CarritoResponse();
            }

            return Page();
        }
        public async Task<IActionResult> OnPost()
        {
            if (item.id == 0)
                return NotFound();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EliminarCarrito");
            var cliente = new HttpClient();
            var solicitud = new HttpRequestMessage(HttpMethod.Delete, string.Format(endpoint, item.id));

            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();

            return RedirectToPage("./Index", new { eliminado = true });

        }
    }
}