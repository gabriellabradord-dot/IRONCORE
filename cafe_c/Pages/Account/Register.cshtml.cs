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
public class RegisterModel : PageModel
{
    private readonly CafeDbContext _db;

    public RegisterModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Tu nombre completo es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 40 caracteres.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [StringLength(120)]
        [Display(Name = "Correo electrónico (opcional)")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var usuarioLimpio = Input.Usuario.Trim();
        var emailLimpio = string.IsNullOrWhiteSpace(Input.Email) ? null : Input.Email.Trim();

        var existeUsuario = await _db.Usuarios.AnyAsync(u =>
            u.NombreUsuario.ToLower() == usuarioLimpio.ToLower());

        if (existeUsuario)
        {
            ModelState.AddModelError("Input.Usuario", "Ese nombre de usuario ya está registrado.");
            return Page();
        }

        if (emailLimpio is not null)
        {
            var existeEmail = await _db.Usuarios.AnyAsync(u =>
                u.Email != null && u.Email.ToLower() == emailLimpio.ToLower());
            if (existeEmail)
            {
                ModelState.AddModelError("Input.Email", "Ese correo electrónico ya está en uso.");
                return Page();
            }
        }

        var nuevoUsuario = new Usuario
        {
            NombreCompleto = Input.NombreCompleto.Trim(),
            NombreUsuario = usuarioLimpio,
            Email = emailLimpio,
            Contrasena = Input.Contrasena,
            Rol = RolUsuario.Cliente,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        _db.Usuarios.Add(nuevoUsuario);
        await _db.SaveChangesAsync();

        var tokenCliente = new TokenAcceso
        {
            Token = $"tok_cliente_{Guid.NewGuid():N}",
            UsuarioId = nuevoUsuario.Id,
            Rol = RolUsuario.Cliente,
            Descripcion = $"Token de cliente {nuevoUsuario.NombreUsuario}",
            Activo = true,
            FechaCreacion = DateTime.Now
        };
        _db.TokensAcceso.Add(tokenCliente);
        await _db.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, nuevoUsuario.Id.ToString()),
            new(ClaimTypes.Name, nuevoUsuario.NombreUsuario),
            new("NombreCompleto", nuevoUsuario.NombreCompleto),
            new("TokenAcceso", tokenCliente.Token),
            new(ClaimTypes.Role, nuevoUsuario.Rol.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

        Response.Cookies.Append(TokenAccesoMiddleware.TokenCookieName, tokenCliente.Token, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(8)
        });

        TempData["Success"] = $"¡Bienvenido(a), {nuevoUsuario.NombreCompleto}! Tu cuenta fue creada.";
        return RedirectToPage("/Tienda/Index");
    }
}
