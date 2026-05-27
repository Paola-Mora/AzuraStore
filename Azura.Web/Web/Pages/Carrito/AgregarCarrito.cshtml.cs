using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Security.Claims;

namespace Web.Pages.Carrito
{
    [Authorize]
    public class AgregarCarritoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        [BindProperty]
        public CarritoRequest item { get; set; } = new CarritoRequest();

        public AgregarCarritoModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }


        public IActionResult OnGet(int idProducto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int idUsuario))
            {
                return RedirectToPage("/Seguridad/Login");
            }

            item.idProducto = idProducto;
            item.idUsuario = idUsuario;
            
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "AgregarCarrito");
            var cliente = new HttpClient();

            var respuesta = await cliente.PostAsJsonAsync(endpoint, item);

            if (respuesta.IsSuccessStatusCode)
            {
             
                return RedirectToPage("./IndexCarrito");
            }

            return Page();
        }
    }
}
