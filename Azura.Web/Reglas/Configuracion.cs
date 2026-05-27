using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos.Servicios;
using Microsoft.Extensions.Configuration;

namespace Reglas
{
    public class Configuracion : IConfiguracion
    {
        private IConfiguration _configuration;

        public Configuracion(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string ObtenerMetodo(string seccion, string nombre)
        {
            var config = _configuration.GetSection(seccion).Get<APIEndPoint>();

            if (config == null)
                throw new Exception($"No existe la sección: {seccion}");

            if (config.Metodos == null)
                throw new Exception($"La sección {seccion} no tiene métodos definidos");

            var metodo = config.Metodos.FirstOrDefault(m => m.Nombre == nombre);

            if (metodo == null)
                throw new Exception($"No existe el método: {nombre} en {seccion}");

            if (string.IsNullOrEmpty(config.UrlBase))
                throw new Exception($"No existe UrlBase en la sección {seccion}");

            return $"{config.UrlBase}/{metodo.Valor}";
        }

        public string ObtenerValor(string llave)
        {
            return _configuration.GetSection(llave).Value;
        }

        private string? ObtenerUrlBase(string seccion)
        {
            return _configuration.GetSection(seccion).Get<APIEndPoint>().UrlBase;
        }
    }
}

