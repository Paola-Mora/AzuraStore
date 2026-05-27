using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace Web.Pages.Producto
{
    [Authorize(Roles = "Administrador")]
    public class EditarProductoModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public ProductoResponse item { get; set; } = new ProductoResponse();

        public List<SelectListItem> TiposProducto { get; set; } = new List<SelectListItem>();

        public EditarProductoModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (id == 0)
                return NotFound();

            try
            {
                await CargarTiposProducto();

                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.GetAsync(string.Format(endpoint, id));

                if (respuesta.IsSuccessStatusCode)
                {
                    var resultado = await respuesta.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    item = JsonSerializer.Deserialize<ProductoResponse>(resultado, opciones) ?? new ProductoResponse();
                }
            }
            catch
            {
                item = new ProductoResponse();
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (item.id == 0)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await CargarTiposProducto();
                return Page();
            }

            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EditarProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.PutAsJsonAsync(
                    string.Format(endpoint, item.id),
                    new ProductoRequest
                    {
                        descripcion = item.descripcion,
                        precio = item.precio,
                        stock = item.stock,
                        idTipoProducto = item.idTipoProducto,
                        idEstado = item.idEstado
                    });

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToPage("./Index");
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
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

        private async Task CargarTiposProducto()
        {
            try
            {
                string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerTiposProducto");
                var cliente = _httpClientFactory.CreateClient("api");

                var respuesta = await cliente.GetAsync(endpoint);

                if (respuesta.IsSuccessStatusCode)
                {
                    var resultado = await respuesta.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    // Intentar deserializar como TipoProductoResponse
                    var tipos = JsonSerializer.Deserialize<List<TipoProductoResponse>>(resultado, opciones);
                    
                    if (tipos == null || tipos.Count == 0)
                    {
                        // Si no funciona, intentar como objeto din�mico y mapear manualmente
                        var tiposAnonimos = JsonSerializer.Deserialize<List<dynamic>>(resultado, opciones);
                        if (tiposAnonimos != null && tiposAnonimos.Count > 0)
                        {
                            tipos = new List<TipoProductoResponse>();
                            foreach (var tipo in tiposAnonimos)
                            {
                                // Intentar m�ltiples nombres de propiedad posibles
                                var tipoStr = tipo.ToString();
                                var tipoObj = JsonSerializer.Deserialize<Dictionary<string, object>>(tipoStr, opciones);
                                
                                if (tipoObj != null)
                                {
                                    var id = 0;
                                    var nombre = "";
                                    
                                    // Buscar el id
                                    if (tipoObj.ContainsKey("id")) int.TryParse(tipoObj["id"].ToString(), out id);
                                    
                                    // Buscar el nombre - intentar m�ltiples variaciones
                                    if (tipoObj.ContainsKey("nombre")) nombre = tipoObj["nombre"].ToString();
                                    else if (tipoObj.ContainsKey("tipoProducto")) nombre = tipoObj["tipoProducto"].ToString();
                                    else if (tipoObj.ContainsKey("tipoproducto")) nombre = tipoObj["tipoproducto"].ToString();
                                    
                                    tipos.Add(new TipoProductoResponse { id = id, nombre = nombre });
                                }
                            }
                        }
                    }

                    tipos = tipos ?? new List<TipoProductoResponse>();

                    TiposProducto = tipos.Select(t => new SelectListItem
                    {
                        Value = t.id.ToString(),
                        Text = t.nombre ?? t.nombre ?? "Sin nombre"
                    }).ToList();

                    if (!TiposProducto.Any())
                    {
                        ModelState.AddModelError("", "No hay tipos de productos disponibles. Verifica que la base de datos tenga registros.");
                    }
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error al cargar tipos de productos (HTTP {respuesta.StatusCode}): {errorContent}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar tipos: {ex.Message}");
                TiposProducto = new List<SelectListItem>();
            }
        }
    }
}

