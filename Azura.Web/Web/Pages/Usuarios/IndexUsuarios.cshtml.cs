using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Usuarios
{
    [Authorize(Roles = "Administrador")]
    public class IndexUsuariosModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        public IList<UsuarioResponse> usuarios { get; set; } = new List<UsuarioResponse>();

        public IndexUsuariosModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public async Task<IActionResult> OnGet()
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerUsuarios");

            using var cliente = ObtenerClienteConToken();
            var solicitud = new HttpRequestMessage(HttpMethod.Get, endpoint);

            var respuesta = await cliente.SendAsync(solicitud);
            var contenido = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Redirect("/Seguridad/Login");
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "No fue posible obtener los usuarios.");
                usuarios = new List<UsuarioResponse>();
                return Page();
            }

            var opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            usuarios = JsonSerializer.Deserialize<List<UsuarioResponse>>(contenido, opciones)
                       ?? new List<UsuarioResponse>();

            return Page();
        }

        private HttpClient ObtenerClienteConToken()
        {
            var token = HttpContext.Session.GetString("AccessToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new Exception("No se encontr� el token en Session.");
            }

            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            return cliente;
        }
    }
}
