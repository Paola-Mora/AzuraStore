using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text.Json;

namespace Web.Pages.Seguridad
{
    public class LoginModel : PageModel
    {
        private readonly IConfiguracion _configuracion;

        [BindProperty]
        public LoginRequest LoginRequest { get; set; }

        public LoginModel(IConfiguracion configuracion)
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

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "Login");
            var cliente = new HttpClient();
            var respuesta = await cliente.PostAsJsonAsync(endpoint, LoginRequest);

            if (respuesta.IsSuccessStatusCode)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(resultado, opciones);

                if (loginResponse != null && loginResponse.Usuario != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, $"{loginResponse.Usuario.nombre} {loginResponse.Usuario.primerApellido}"),
                        new Claim(ClaimTypes.Email, loginResponse.Usuario.correo),
                        new Claim(ClaimTypes.NameIdentifier, loginResponse.Usuario.id.ToString()),
                        new Claim(ClaimTypes.Role, string.Equals(loginResponse.Usuario.tipoUsuario, "administrador", StringComparison.OrdinalIgnoreCase) ? "Administrador" : "Cliente")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme, 
                        new ClaimsPrincipal(claimsIdentity),
                        new AuthenticationProperties
                        {
                            IsPersistent = true,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(120)
                        });

                    HttpContext.Session.SetString("AccessToken", loginResponse.Token ?? "");
                    return RedirectToPage("/Index");
                }
            }

            TempData["MensajeError"] = "Correo o contraseña incorrectos.";
            return Page();
        }
    }
}


