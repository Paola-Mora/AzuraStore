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
    public class DetalleModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public DetalleModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public IList<DetallePedidoResponse> Detalles { get; set; } = default!;
        public PedidoResponse Pedido { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            // Validar que el pedido pertenece al usuario actual por seguridad
            string endpointPedidos = string.Format(_configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerPedidosPorUsuario"), idUsuario);
            
            var cliente = new HttpClient();
            var respuestaPedidos = await cliente.GetAsync(endpointPedidos);

            if (!respuestaPedidos.IsSuccessStatusCode)
            {
                return RedirectToPage("/Pedidos/MisPedidos");
            }

            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var jsonPedidos = await respuestaPedidos.Content.ReadAsStringAsync();
            var misPedidos = JsonSerializer.Deserialize<List<PedidoResponse>>(jsonPedidos, opciones) ?? new List<PedidoResponse>();

            var miPedido = misPedidos.FirstOrDefault(p => p.id == id);
            if (miPedido == null)
            {
                // El pedido no existe o no le pertenece
                return Unauthorized();
            }

            Pedido = miPedido;

            // Obtener los detalles
            string endpointDetalle = string.Format(_configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerDetallePedido"), id);
            var respuestaDetalle = await cliente.GetAsync(endpointDetalle);

            if (respuestaDetalle.IsSuccessStatusCode)
            {
                var jsonDetalles = await respuestaDetalle.Content.ReadAsStringAsync();
                Detalles = JsonSerializer.Deserialize<List<DetallePedidoResponse>>(jsonDetalles, opciones) ?? new List<DetallePedidoResponse>();
            }
            else
            {
                Detalles = new List<DetallePedidoResponse>();
            }

            return Page();
        }
    }
}
