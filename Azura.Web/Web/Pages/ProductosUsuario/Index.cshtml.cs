using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.ProductosUsuario
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguracion _configuracion;
        private readonly IHttpClientFactory _httpClientFactory;

        public List<ProductoResponse> Productos { get; set; } = new();
        public List<TipoProductoResponse> TiposProducto { get; set; } = new();
        public List<ProductoResponse> ProductosFiltrados { get; set; } = new();
        public List<CategoriaProductosViewModel> CategoriasConProductos { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? TipoSeleccionado { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Buscar { get; set; }

        public bool HayFiltros => TipoSeleccionado.HasValue || !string.IsNullOrWhiteSpace(Buscar);

        public IndexModel(IConfiguracion configuracion, IHttpClientFactory httpClientFactory)
        {
            _configuracion = configuracion;
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGet()
        {
            await CargarTiposProducto();
            await CargarProductos();
            AplicarFiltros();
            ConstruirVistaPorCategorias();
        }

        private async Task CargarTiposProducto()
        {
            try
            {
                var endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerTiposProducto");
                var cliente = _httpClientFactory.CreateClient("api");
                var respuesta = await cliente.GetAsync(endpoint);

                if (!respuesta.IsSuccessStatusCode)
                {
                    TiposProducto = new List<TipoProductoResponse>();
                    return;
                }

                var contenido = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                TiposProducto = JsonSerializer.Deserialize<List<TipoProductoResponse>>(contenido, opciones) ?? new List<TipoProductoResponse>();
            }
            catch
            {
                TiposProducto = new List<TipoProductoResponse>();
            }
        }

        private async Task CargarProductos()
        {
            try
            {
                var endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerProductos");
                var cliente = _httpClientFactory.CreateClient("api");
                var respuesta = await cliente.GetAsync(endpoint);

                if (!respuesta.IsSuccessStatusCode)
                {
                    Productos = new List<ProductoResponse>();
                    return;
                }

                var contenido = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                Productos = JsonSerializer.Deserialize<List<ProductoResponse>>(contenido, opciones) ?? new List<ProductoResponse>();
            }
            catch
            {
                Productos = new List<ProductoResponse>();
            }
        }

        private void AplicarFiltros()
        {
            IEnumerable<ProductoResponse> consulta = Productos
                .Where(p => p.idEstado == 1)
                .OrderBy(p => p.descripcion);

            if (TipoSeleccionado.HasValue)
            {
                consulta = consulta.Where(p => p.idTipoProducto == TipoSeleccionado.Value);
            }

            if (!string.IsNullOrWhiteSpace(Buscar))
            {
                var termino = Buscar.Trim();
                consulta = consulta.Where(p =>
                    (!string.IsNullOrWhiteSpace(p.descripcion) && p.descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(p.tipoProducto) && p.tipoProducto.Contains(termino, StringComparison.OrdinalIgnoreCase)));
            }

            ProductosFiltrados = consulta.ToList();
        }

        private void ConstruirVistaPorCategorias()
        {
            var productosActivos = Productos.Where(p => p.idEstado == 1).ToList();

            if (TiposProducto.Any())
            {
                CategoriasConProductos = TiposProducto
                    .Select(tipo => new CategoriaProductosViewModel
                    {
                        IdTipoProducto = tipo.id,
                        NombreTipoProducto = tipo.nombre,
                        ImagenCategoria = ObtenerImagenCategoria(tipo.nombre),
                        Productos = productosActivos
                            .Where(p => p.idTipoProducto == tipo.id)
                            .OrderBy(p => p.descripcion)
                            .ToList()
                    })
                    .Where(c => c.Productos.Any())
                    .ToList();

                return;
            }

            CategoriasConProductos = productosActivos
                .GroupBy(p => new { p.idTipoProducto, Nombre = p.tipoProducto ?? "Categoría" })
                .Select(grupo => new CategoriaProductosViewModel
                {
                    IdTipoProducto = grupo.Key.idTipoProducto,
                    NombreTipoProducto = grupo.Key.Nombre,
                    ImagenCategoria = ObtenerImagenCategoria(grupo.Key.Nombre),
                    Productos = grupo.OrderBy(x => x.descripcion).ToList()
                })
                .ToList();
        }

        private static string ObtenerImagenCategoria(string? nombreCategoria)
        {
            if (string.IsNullOrWhiteSpace(nombreCategoria))
            {
                return "/img/banner1.png";
            }

            var nombre = nombreCategoria.ToLowerInvariant();

            if (nombre.Contains("vest")) return "/img/categoria-vestidos.png";
            if (nombre.Contains("blus") || nombre.Contains("camis")) return "/img/categoria-blusas.png";
            if (nombre.Contains("pantal") || nombre.Contains("jean")) return "/img/categoria-pantalones.png";
            if (nombre.Contains("acces") || nombre.Contains("bolso") || nombre.Contains("joy")) return "/img/categoria-accesorios.png";

            return "/img/banner2.png";
        }

        public class CategoriaProductosViewModel
        {
            public int IdTipoProducto { get; set; }
            public string NombreTipoProducto { get; set; } = string.Empty;
            public string ImagenCategoria { get; set; } = string.Empty;
            public List<ProductoResponse> Productos { get; set; } = new();
        }
    }
}
