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
    private readonly CafeDbContext _db;

    public LoginModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; private set; }

    public class InputModel
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [Display(Name = "Usuario")]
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

        var nombreUsuario = (Input.Usuario ?? string.Empty).Trim();
        var contrasena = Input.Contrasena ?? string.Empty;

        var cuenta = await _db.Usuarios
            .Include(u => u.Tokens)
            .FirstOrDefaultAsync(u =>
                u.Activo &&
                u.NombreUsuario.ToLower() == nombreUsuario.ToLower() &&
                u.Contrasena == contrasena);

        if (cuenta is null)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return Page();
        }

        // Obtener o generar el token activo en la tabla TokensAcceso.
        var tokenActivo = cuenta.Tokens.FirstOrDefault(t =>
            t.Activo && (t.FechaExpiracion == null || t.FechaExpiracion > DateTime.Now));

        if (tokenActivo is null)
        {
            tokenActivo = new TokenAcceso
            {
                Token = $"tok_{cuenta.Rol.ToString().ToLowerInvariant()}_{Guid.NewGuid():N}",
                UsuarioId = cuenta.Id,
                Rol = cuenta.Rol,
                Descripcion = $"Sesión web de {cuenta.NombreUsuario}",
                Activo = true,
                FechaCreacion = DateTime.Now
            };
            _db.TokensAcceso.Add(tokenActivo);
            await _db.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
            new(ClaimTypes.Name, cuenta.NombreUsuario),
            new("NombreCompleto", cuenta.NombreCompleto),
            new("TokenAcceso", tokenActivo.Token),
            new(ClaimTypes.Role, cuenta.Rol.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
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

        return cuenta.Rol == RolUsuario.Administrador
            ? RedirectToPage("/Admin/Index")
            : RedirectToPage("/Index");
    }
}
