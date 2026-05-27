using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Usuarios
{
    [Authorize(Roles = "Administrador")]
    public class EliminarUsuarioModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        [BindProperty]
        public UsuarioResponse item { get; set; } = new UsuarioResponse();

        public EliminarUsuarioModel(IConfiguracion configuracion)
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
            }
            catch
            {
                item = new UsuarioResponse();
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (item.id == 0) return NotFound();

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EliminarUsuario");
                var cliente = ObtenerClienteConToken();
                var solicitud = new HttpRequestMessage(HttpMethod.Delete, string.Format(endpoint, item.id));

                var respuesta = await cliente.SendAsync(solicitud);

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToPage("./IndexUsuarios");
                }
                else
                {
                    ModelState.AddModelError("", $"Error al cambiar estado del usuario: {respuesta.StatusCode}");
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return Page();
            }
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
