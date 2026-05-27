using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace Web.Pages.Usuarios
{
    [Authorize(Roles = "Administrador")]
    public class AgregarUsuarioModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public AgregarUsuarioModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        [BindProperty]
        public UsuarioRequest usuario { get; set; }

        [BindProperty]
        public List<SelectListItem> tiposUsuario { get; set; }
     
        public async Task<ActionResult> OnGet()
        {
            await ObtenerTiposUsuario();
            return Page();
        }

        public async Task<ActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            usuario.idEstado = 1;
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "AgregarUsuario");
            var cliente = new HttpClient();
            var solicitud = new HttpRequestMessage(HttpMethod.Post, endpoint);
            var respuesta = await cliente.PostAsJsonAsync(endpoint, usuario);
            respuesta.EnsureSuccessStatusCode();
            return RedirectToPage("./IndexUsuarios");
        }

        private async Task ObtenerTiposUsuario()
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerTiposUsuario");
            var cliente = new HttpClient();
            var solicitud = new HttpRequestMessage(HttpMethod.Get, endpoint);

            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();

            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions
            { PropertyNameCaseInsensitive = true };

            var resultadoDeserializado = JsonSerializer.Deserialize<List<TipoUsuarioResponse>>(resultado, opciones);
            tiposUsuario = resultadoDeserializado.Select(m =>
                new SelectListItem
                {
                    Value = m.id.ToString(),
                    Text = m.tipoUsuario.ToString()
                }
            ).ToList();
        }       
    }
}


