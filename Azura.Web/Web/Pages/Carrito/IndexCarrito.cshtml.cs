using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text.Json;

namespace Web.Pages.Carrito
{
    [Authorize]
    public class IndexCarritoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public IList<CarritoResponse> carrito { get; set; } = new List<CarritoResponse>();
        public IndexCarritoModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;

        }
        public async Task<IActionResult> OnGet()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerCarrito");

            string endpointConUsuario = $"{endpoint}/{idUsuario}";

            var cliente = new HttpClient();

            var respuesta = await cliente.GetAsync(endpointConUsuario);

            if (respuesta.IsSuccessStatusCode)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();

                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                carrito = JsonSerializer.Deserialize<List<CarritoResponse>>(resultado, opciones)
                           ?? new List<CarritoResponse>();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmar()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ConfirmarCompra");

            var cliente = new HttpClient();

            var request = new { idUsuario = idUsuario, idEstado = 1 };

            var respuesta = await cliente.PostAsJsonAsync(endpoint, request);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "¡Compra confirmada exitosamente!";
                return RedirectToPage("/Pedidos/MisPedidos");
            }

            return Page();
        }
    }
}
