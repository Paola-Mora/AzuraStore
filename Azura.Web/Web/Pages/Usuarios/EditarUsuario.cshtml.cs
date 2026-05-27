using Microsoft.AspNetCore.Authorization;
using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Text.Json;

namespace Web.Pages.Usuarios
{
    [Authorize(Roles = "Administrador")]
    public class EditarUsuarioModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        public EditarUsuarioModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        [BindProperty]
        public UsuarioResponse usuarioResponse { get; set; }

        [BindProperty]
        public List<SelectListItem> tiposUsuario { get; set; }

        [BindProperty]
        public int tipoUsuarioSeleccionado { get; set; }

        public async Task<ActionResult> OnGet(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerUsuario");
            var cliente = new HttpClient();
            var solicitud = new HttpRequestMessage(HttpMethod.Get, string.Format(endpoint, id));

            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();

            if (respuesta.StatusCode == HttpStatusCode.OK)
            {
                await ObtenerTiposUsuario();

                var resultado = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                usuarioResponse = JsonSerializer.Deserialize<UsuarioResponse>(resultado, opciones);

                if (usuarioResponse != null)
                {
                    tipoUsuarioSeleccionado = usuarioResponse.idTipoUsuario;

                    tiposUsuario = tiposUsuario.Select(t => new SelectListItem
                    {
                        Value = t.Value,
                        Text = t.Text,
                        Selected = t.Value == usuarioResponse.idTipoUsuario.ToString()
                    }).ToList();
                }
            }
            return Page();
        }

        public async Task<ActionResult> OnPost()
        {
            await ObtenerTiposUsuario();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var usuarioActual = await ObtenerUsuarioInterno(usuarioResponse.id);

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EditarUsuario");
            var cliente = new HttpClient();

            var respuesta = await cliente.PutAsJsonAsync<UsuarioRequest>(
                string.Format(endpoint, usuarioResponse.id),
                new UsuarioRequest
                {
                    nombre = usuarioResponse.nombre,
                    primerApellido = usuarioResponse.primerApellido,
                    segundoApellido = usuarioResponse.segundoApellido,
                    telefono = usuarioResponse.telefono,
                    correo = usuarioResponse.correo,
                    direccion = usuarioResponse.direccion,
                    idTipoUsuario = tipoUsuarioSeleccionado,
                    idEstado = usuarioActual.idEstado,
                    contrasena = "********" // Dummy value to pass API [Required] validation
                });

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
            {
                PropertyNameCaseInsensitive = true
            };

            var resultadoDeserializado = JsonSerializer.Deserialize<List<TipoUsuarioResponse>>(resultado, opciones);

            tiposUsuario = resultadoDeserializado.Select(t =>
                new SelectListItem
                {
                    Value = t.id.ToString(),
                    Text = t.tipoUsuario
                }
            ).ToList();
        }

        private async Task<UsuarioResponse> ObtenerUsuarioInterno(int id)
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerUsuario");
            var cliente = new HttpClient();
            var solicitud = new HttpRequestMessage(HttpMethod.Get, string.Format(endpoint, id));

            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();

            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<UsuarioResponse>(resultado, opciones);
        }
    }
}

