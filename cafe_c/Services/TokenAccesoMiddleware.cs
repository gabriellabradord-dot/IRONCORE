using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Services;

/// <summary>
/// Intercepta cada petición entrante y valida su token contra la tabla TokensAcceso en SQLite.
/// Soporta header Authorization: Bearer &lt;token&gt;, X-Auth-Token, query ?token= o cookie CafeCore.Token.
/// Si el token pertenece a un Administrador, habilita acceso a pedidos pendientes, gastos mensuales y stock de café.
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

            if (registroToken is not null)
            {
                var nombreUsuario = registroToken.Usuario?.NombreUsuario ?? "usuario";
                var nombreCompleto = registroToken.Usuario?.NombreCompleto ?? nombreUsuario;

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, registroToken.UsuarioId.ToString()),
                    new(ClaimTypes.Name, nombreUsuario),
                    new("NombreCompleto", nombreCompleto),
                    new("TokenAcceso", registroToken.Token),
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

        // Protección explícita por token para los endpoints JSON administrativos.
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

            if (!context.User.IsInRole(nameof(RolUsuario.Administrador)))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Acceso denegado. El token recibido no tiene permisos de Administrador."
                });
                return;
            }
        }

        await _next(context);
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
