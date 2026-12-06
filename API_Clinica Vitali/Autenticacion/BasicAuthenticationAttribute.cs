using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text;

namespace API_Clinica_Vitali.Autenticación
{
    // Clase encargada de validar el acceso mediante autenticación básica.
    public class BasicAuthenticationAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Obtiene el encabezado Authorization enviado por el cliente.
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            // Verifica que exista el encabezado y que corresponda al esquema Basic.
            if (!string.IsNullOrEmpty(authHeader) &&
                authHeader.StartsWith("Basic "))
            {
                // Obtiene y decodifica el token Base64.
                var token = authHeader.Substring("Basic ".Length).Trim();

                var credenciales =
                    Encoding.UTF8.GetString(
                        Convert.FromBase64String(token));

                var partes = credenciales.Split(':');

                // Verifica que se reciban usuario y contraseña.
                if (partes.Length == 2)
                {
                    var usuario = partes[0].Trim();
                    var contraseña = partes[1].Trim();

                    // Valida las credenciales configuradas.
                    if (usuario.Equals("xfxb", StringComparison.OrdinalIgnoreCase)
                        && contraseña == "1008")
                    {
                        var claims = new[]
                        {
                            new Claim(ClaimTypes.Name, usuario)
                        };

                        var identity = new ClaimsIdentity(claims, "Basic");
                        var principal = new ClaimsPrincipal(identity);

                        context.HttpContext.User = principal;
                        return;
                    }
                }
            }

            // Respuesta cuando las credenciales son incorrectas.
            context.Result = new JsonResult(new
            {
                codigo = 401,
                mensaje = "Acceso no autorizado. Por favor, verifica tus credenciales."
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }
    }
}