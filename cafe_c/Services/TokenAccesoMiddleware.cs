using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Services;

/// <summary>
/// Valida cada petición entrante contra TokensAcceso verificando la diferenciación en BD:
/// el Administrador requiere TipoCredencial = 'ADMIN_PRIVILEGIADO' y ClaveFirma válida;
/// el Cliente normal usa TipoCredencial = 'CLIENTE_TIENDA'.
/// </summary>
public sealed class TokenAccesoMiddleware
{
    public const string TokenCookieName = "CafeCore.Token";

    private readonly RequestDelegate _next;

    public TokenAccesoMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, CafeDbContext db)
    {
        var (tokenRecibido, vinoPorQuery) = ExtraerToken(context.Request);

        if (!string.IsNullOrWhiteSpace(tokenRecibido))
        {
            var ahora = DateTime.Now;
            var registroToken = await db.TokensAcceso
                .AsNoTracking()
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t =>
                    t.Token == tokenRecibido &&
                    t.Activo &&
                    (t.Usuario == null || t.Usuario.Activo) &&
                    (t.FechaExpiracion == null || t.FechaExpiracion > ahora));

            if (registroToken is not null && EsCredencialCoherente(registroToken))
            {
                var nombreUsuario = registroToken.Usuario?.Email ?? registroToken.Usuario?.NombreUsuario ?? "usuario";
                var nombreCompleto = registroToken.Usuario?.NombreCompleto ?? nombreUsuario;

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, registroToken.UsuarioId.ToString()),
                    new(ClaimTypes.Name, nombreUsuario),
                    new(ClaimTypes.Email, registroToken.Usuario?.Email ?? string.Empty),
                    new("NombreCompleto", nombreCompleto),
                    new("TokenAcceso", registroToken.Token),
                    new("TipoCredencial", registroToken.TipoCredencial),
                    new("Permisos", registroToken.PermisosAsignados),
                    new(ClaimTypes.Role, registroToken.Rol.ToString())
                };

                var identity = new ClaimsIdentity(claims, "TokenAcceso");
                context.User = new ClaimsPrincipal(identity);

                if (vinoPorQuery)
                {
                    context.Response.Cookies.Append(TokenCookieName, registroToken.Token, new CookieOptions
                    {
                        HttpOnly = true,
                        IsEssential = true,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddHours(8)
                    });
                }
            }
        }

        if (context.Request.Path.StartsWithSegments("/api/admin"))
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Token requerido. Envía un token válido en Authorization: Bearer <token>, X-Auth-Token o ?token=."
                });
                return;
            }

            if (!context.User.IsInRole(nameof(RolUsuario.Administrador)) ||
                context.User.FindFirstValue("TipoCredencial") != TokenAcceso.CredencialAdmin)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Acceso denegado. Se requiere credencial ADMIN_PRIVILEGIADO."
                });
                return;
            }
        }

        await _next(context);
    }

    private static bool EsCredencialCoherente(TokenAcceso token)
    {
        if (token.Rol == RolUsuario.Administrador)
        {
            return token.TipoCredencial == TokenAcceso.CredencialAdmin &&
                   !string.IsNullOrWhiteSpace(token.ClaveFirma);
        }

        return token.TipoCredencial == TokenAcceso.CredencialCliente &&
               token.ClaveFirma is null;
    }

    private static (string? Token, bool VinoPorQuery) ExtraerToken(HttpRequest request)
    {
        var authHeader = request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(authHeader) &&
            authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return (authHeader["Bearer ".Length..].Trim(), false);
        }

        if (request.Headers.TryGetValue("X-Auth-Token", out var customHeader) &&
            !string.IsNullOrWhiteSpace(customHeader))
        {
            return (customHeader.ToString().Trim(), false);
        }

        if (request.Query.TryGetValue("token", out var queryToken) &&
            !string.IsNullOrWhiteSpace(queryToken))
        {
            return (queryToken.ToString().Trim(), true);
        }

        if (request.Cookies.TryGetValue(TokenCookieName, out var cookieToken) &&
            !string.IsNullOrWhiteSpace(cookieToken))
        {
            return (cookieToken.Trim(), false);
        }

        return (null, false);
    }
}
