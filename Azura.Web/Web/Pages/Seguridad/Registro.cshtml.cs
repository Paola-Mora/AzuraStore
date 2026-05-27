using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Web.Pages.Seguridad
{
    public class RegistroModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        [BindProperty]
        public UsuarioRequest Usuario { get; set; } = new UsuarioRequest();

        public RegistroModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Cliente por defecto (id 2)
            Usuario.idTipoUsuario = 2;
            // Activo por defecto
            Usuario.idEstado = 1;

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "Registro");
            var cliente = new HttpClient();
            var respuesta = await cliente.PostAsJsonAsync(endpoint, Usuario);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["MensajeExito"] = "Registro exitoso. Ya puedes iniciar sesión.";
                return RedirectToPage("/Seguridad/Login");
            }
            else 
            {
                var error = await respuesta.Content.ReadAsStringAsync();
                TempData["MensajeError"] = "Error al registrar: " + error;
                return Page();
            }
        }
    }
}
