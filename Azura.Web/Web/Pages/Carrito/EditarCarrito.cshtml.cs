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
    public class EditarCarritoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        [BindProperty]
        public CarritoResponse item { get; set; } = new CarritoResponse();

        public EditarCarritoModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }
        public async Task<IActionResult> OnGet(int id)
        {
            if (id == 0) return NotFound();

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerCarrito") + $"/{idUsuario}";

            var cliente = new HttpClient();
            var respuesta = await cliente.GetAsync(endpoint);

            if (respuesta.IsSuccessStatusCode)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var lista = JsonSerializer.Deserialize<List<CarritoResponse>>(resultado, opciones);

            
                item = lista.FirstOrDefault(x => x.id == id);

                if (item == null) return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (item.id == 0)
                return NotFound();

            if (!ModelState.IsValid)
                return Page();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EditarCarrito");

            var cliente = new HttpClient();

            var respuesta = await cliente.PutAsJsonAsync(
                string.Format(endpoint, item.id),
                new CarritoRequest
                {
                    idUsuario = item.idUsuario,
                    idProducto = item.idProducto,
                    cantidad = item.cantidad
                });
            respuesta.EnsureSuccessStatusCode();

            return RedirectToPage("./Index");
        }
    }
}
