using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private static readonly ConcurrentDictionary<string, (int Intentos, DateTime? BloqueadoHasta)> ControlIntentos = new();

    private readonly CafeDbContext _db;

    public LoginModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; private set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Ingresa tu correo electrónico o usuario.")]
        [Display(Name = "Correo electrónico o usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;
    }

    public IActionResult OnGet(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return User.IsInRole(nameof(RolUsuario.Administrador))
                ? RedirectToPage("/Admin/Index")
                : RedirectToPage("/Index");
        }

        ReturnUrl = returnUrl;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
            return Page();

        var identificador = (Input.Usuario ?? string.Empty).Trim().ToLowerInvariant();
        var contrasena = Input.Contrasena ?? string.Empty;
        var claveIntento = $"{HttpContext.Connection.RemoteIpAddress}:{identificador}";

        if (ControlIntentos.TryGetValue(claveIntento, out var registro) &&
            registro.BloqueadoHasta.HasValue &&
            registro.BloqueadoHasta.Value > DateTime.UtcNow)
        {
            var segs = Math.Max(1, (int)(registro.BloqueadoHasta.Value - DateTime.UtcNow).TotalSeconds);
            ModelState.AddModelError(string.Empty, $"Demasiados intentos fallidos. Espera {segs} segundos antes de volver a intentarlo.");
            return Page();
        }

        var cuenta = await _db.Usuarios
            .Include(u => u.Tokens)
            .FirstOrDefaultAsync(u =>
                u.Activo &&
                (u.Email.ToLower() == identificador || u.NombreUsuario.ToLower() == identificador));

        if (cuenta is null || !SeguridadPassword.Verificar(contrasena, cuenta.Contrasena))
        {
            ControlIntentos.AddOrUpdate(
                claveIntento,
                _ => (1, null),
                (_, actual) =>
                {
                    var nuevos = actual.Intentos + 1;
                    return nuevos >= 5
                        ? (0, DateTime.UtcNow.AddMinutes(2))
                        : (nuevos, null);
                });

            ModelState.AddModelError(string.Empty, "Correo/usuario o contraseña incorrectos.");
            return Page();
        }

        ControlIntentos.TryRemove(claveIntento, out _);

        var esAdmin = cuenta.Rol == RolUsuario.Administrador;
        var tokenActivo = cuenta.Tokens.FirstOrDefault(t =>
            t.Activo &&
            (t.FechaExpiracion == null || t.FechaExpiracion > DateTime.Now) &&
            t.TipoCredencial == (esAdmin ? TokenAcceso.CredencialAdmin : TokenAcceso.CredencialCliente));

        if (tokenActivo is null)
        {
            tokenActivo = new TokenAcceso
            {
                Token = esAdmin
                    ? $"adm_shield_{Guid.NewGuid():N}"
                    : $"cli_tienda_{Guid.NewGuid():N}",
                UsuarioId = cuenta.Id,
                Rol = cuenta.Rol,
                TipoCredencial = esAdmin ? TokenAcceso.CredencialAdmin : TokenAcceso.CredencialCliente,
                PermisosAsignados = esAdmin ? TokenAcceso.PermisosAdminDefault : TokenAcceso.PermisosClienteDefault,
                ClaveFirma = esAdmin ? TokenAcceso.SelloAdminDefault : null,
                Descripcion = $"Sesión autenticada de {cuenta.Email}",
                Activo = true,
                FechaCreacion = DateTime.Now
            };
            _db.TokensAcceso.Add(tokenActivo);
            await _db.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
            new(ClaimTypes.Name, cuenta.Email),
            new(ClaimTypes.Email, cuenta.Email),
            new("NombreCompleto", cuenta.NombreCompleto),
            new("TokenAcceso", tokenActivo.Token),
            new("TipoCredencial", tokenActivo.TipoCredencial),
            new(ClaimTypes.Role, cuenta.Rol.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

        Response.Cookies.Append(TokenAccesoMiddleware.TokenCookieName, tokenActivo.Token, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(8)
        });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return esAdmin
            ? RedirectToPage("/Admin/Index")
            : RedirectToPage("/Index");
    }
}
