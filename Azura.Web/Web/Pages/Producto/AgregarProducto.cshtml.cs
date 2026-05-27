using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;
using System.Text.Json;

namespace Web.Pages.Producto
{
    [Authorize(Roles = "Administrador")]
    public class AgregarProductoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public ProductoRequest item { get; set; } = new ProductoRequest();

        [BindProperty]
        public TipoProductoRequest NuevoTipoProducto { get; set; } = new TipoProductoRequest();

        public List<SelectListItem> TiposProducto { get; set; } = new List<SelectListItem>();

        public AgregarProductoModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGet()
        {
            await CargarTiposProducto();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                await CargarTiposProducto();
                return Page();
            }

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "AgregarProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.PostAsJsonAsync(endpoint, item);

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToPage("./Index");
                }
                else
                {
                    ModelState.AddModelError("", $"Error al guardar el producto: {respuesta.StatusCode}");
                    await CargarTiposProducto();
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                await CargarTiposProducto();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostCrearTipoProducto()
        {
            if (string.IsNullOrWhiteSpace(NuevoTipoProducto?.nombre))
            {
                return BadRequest(new { ok = false, message = "El nombre del tipo de producto es requerido." });
            }

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "AgregarTipoProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.PostAsJsonAsync(endpoint, NuevoTipoProducto);

                if (!respuesta.IsSuccessStatusCode)
                {
                    return BadRequest(new { ok = false, message = $"No se pudo crear el tipo de producto: {respuesta.StatusCode}" });
                }

                var tipos = await ObtenerTiposProductoLista();
                var tipoCreado = tipos
                    .Where(t => !string.IsNullOrWhiteSpace(t.nombre) && t.nombre.Equals(NuevoTipoProducto.nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(t => t.id)
                    .FirstOrDefault();

                if (tipoCreado == null)
                {
                    return new Microsoft.AspNetCore.Mvc.JsonResult(new
                    {
                        ok = true,
                        message = "Tipo de producto creado correctamente.",
                        id = 0,
                        nombre = NuevoTipoProducto.nombre.Trim()
                    });
                }

                return new Microsoft.AspNetCore.Mvc.JsonResult(new
                {
                    ok = true,
                    message = "Tipo de producto creado correctamente.",
                    id = tipoCreado.id,
                    nombre = tipoCreado.nombre
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ok = false, message = $"Error al crear tipo de producto: {ex.Message}" });
            }
        }

        private async Task CargarTiposProducto()
        {
            try
            {
                var tipos = await ObtenerTiposProductoLista();

                TiposProducto = tipos.Select(t => new SelectListItem
                {
                    Value = t.id.ToString(),
                    Text = t.nombre ?? "Sin nombre"
                }).ToList();

                if (!TiposProducto.Any())
                {
                    ModelState.AddModelError("", "No hay tipos de productos disponibles. Verifica que la base de datos tenga registros.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar tipos de productos: {ex.Message}");
                TiposProducto = new List<SelectListItem>();
            }
        }

        private async Task<List<TipoProductoResponse>> ObtenerTiposProductoLista()
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerTiposProducto");
            var cliente = _httpClientFactory.CreateClient("api");

            var respuesta = await cliente.GetAsync(endpoint);

            if (!respuesta.IsSuccessStatusCode)
            {
                return new List<TipoProductoResponse>();
            }

            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var tipos = JsonSerializer.Deserialize<List<TipoProductoResponse>>(resultado, opciones);

            if (tipos != null && tipos.Count > 0)
            {
                return tipos;
            }

            var tiposAnonimos = JsonSerializer.Deserialize<List<dynamic>>(resultado, opciones);
            if (tiposAnonimos == null || tiposAnonimos.Count == 0)
            {
                return new List<TipoProductoResponse>();
            }

            tipos = new List<TipoProductoResponse>();
            foreach (var tipo in tiposAnonimos)
            {
                var tipoStr = tipo.ToString();
                var tipoObj = JsonSerializer.Deserialize<Dictionary<string, object>>(tipoStr, opciones);

                if (tipoObj == null)
                {
                    continue;
                }

                var id = 0;
                var nombre = string.Empty;

                if (tipoObj.ContainsKey("id")) int.TryParse(tipoObj["id"].ToString(), out id);

                if (tipoObj.ContainsKey("nombre")) nombre = tipoObj["nombre"]?.ToString() ?? string.Empty;
                else if (tipoObj.ContainsKey("tipoProducto")) nombre = tipoObj["tipoProducto"]?.ToString() ?? string.Empty;
                else if (tipoObj.ContainsKey("tipoproducto")) nombre = tipoObj["tipoproducto"]?.ToString() ?? string.Empty;

                tipos.Add(new TipoProductoResponse { id = id, nombre = nombre });
            }

            return tipos;
        }
    }
}
