using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text.Json;

namespace Web.Pages.Pedidos
{
    [Authorize]
    public class MisPedidosModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public IList<PedidoResponse> Pedidos { get; set; } = new List<PedidoResponse>();

        public MisPedidosModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            string endpoint = string.Format(_configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerPedidosPorUsuario"), idUsuario);

            var cliente = new HttpClient();
            var respuesta = await cliente.GetAsync(endpoint);

            if (respuesta.IsSuccessStatusCode)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                Pedidos = JsonSerializer.Deserialize<List<PedidoResponse>>(resultado, opciones) 
                          ?? new List<PedidoResponse>();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostCancelarAsync(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            string endpoint = string.Format(_configuracion.ObtenerMetodo("ApiEndPoints", "CancelarPedido"), id, idUsuario);

            var cliente = new HttpClient();
            var respuesta = await cliente.PutAsync(endpoint, null);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Pedido cancelado correctamente y stock devuelto.";
            }
            else
            {
                var content = await respuesta.Content.ReadAsStringAsync();
                TempData["MensajeError"] = "Error al cancelar: " + content;
            }

            return RedirectToPage();
        }
    }
}
