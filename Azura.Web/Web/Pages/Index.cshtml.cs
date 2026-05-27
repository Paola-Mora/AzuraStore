using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<IndexModel> _logger;

        public IList<ProductoResponse> UltimosAgregados { get; set; } = new List<ProductoResponse>();

        public IndexModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory, ILogger<IndexModel> logger)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task OnGet()
        {
            try
            {
                var endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerProductos");
                var cliente = _httpClientFactory.CreateClient("api");
                var respuesta = await cliente.GetAsync(endpoint);

                if (!respuesta.IsSuccessStatusCode)
                {
                    UltimosAgregados = new List<ProductoResponse>();
                    return;
                }

                var contenido = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var productos = JsonSerializer.Deserialize<List<ProductoResponse>>(contenido, opciones) ?? new List<ProductoResponse>();

                UltimosAgregados = productos
                    .Where(p => p.idEstado == 1)
                    .OrderByDescending(p => p.id)
                    .Take(3)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los últimos productos agregados.");
                UltimosAgregados = new List<ProductoResponse>();
            }
        }
    }
}
