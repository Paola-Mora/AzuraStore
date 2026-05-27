using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Usuarios
{
    [Authorize(Roles = "Administrador")]
    public class DetalleUsuarioModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public UsuarioResponse item { get; set; } = new UsuarioResponse();

        public DetalleUsuarioModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (id == 0) return NotFound();

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerUsuario");
                var cliente = ObtenerClienteConToken();
                var respuesta = await cliente.GetAsync(string.Format(endpoint, id));

                if (respuesta.IsSuccessStatusCode)
                {
                    var resultado = await respuesta.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    item = JsonSerializer.Deserialize<UsuarioResponse>(resultado, opciones) ?? new UsuarioResponse();
                }
                else
                {
                    return NotFound();
                }
            }
            catch
            {
                return NotFound();
            }

            return Page();
        }

        private HttpClient ObtenerClienteConToken()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            var cliente = new HttpClient();
            if (!string.IsNullOrWhiteSpace(token))
            {
                cliente.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return cliente;
        }
    }
}
