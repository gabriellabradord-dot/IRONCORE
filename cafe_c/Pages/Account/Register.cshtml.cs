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

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [StringLength(120)]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [StringLength(40, ErrorMessage = "El usuario no puede superar los 40 caracteres.")]
        [Display(Name = "Usuario (opcional)")]
        public string? Usuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string? ConfirmarContrasena { get; set; }
    }

    public IActionResult OnGet()
    {
        // Permitir siempre abrir el formulario de crear usuario sin rebotar silenciosamente.
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Si el formulario no envía ConfirmarContrasena (p.ej. cliente automatizado), sincronizarlo con Contrasena.
        if (string.IsNullOrEmpty(Input.ConfirmarContrasena) && !string.IsNullOrEmpty(Input.Contrasena))
        {
            Input.ConfirmarContrasena = Input.Contrasena;
            ModelState.Remove("Input.ConfirmarContrasena");
        }

        if (!ModelState.IsValid)
            return Page();

        var emailLimpio = Input.Email.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(u => u.Email.ToLower() == emailLimpio))
        {
            ModelState.AddModelError("Input.Email", "Ese correo electrónico ya está registrado.");
            return Page();
        }

        var baseUsuario = string.IsNullOrWhiteSpace(Input.Usuario)
            ? emailLimpio.Split('@')[0]
            : Input.Usuario.Trim().ToLowerInvariant();

        if (baseUsuario.Length < 3)
        {
            baseUsuario = $"cli_{baseUsuario}";
        }

        var usuarioFinal = baseUsuario;
        var sufijo = 1;
        while (await _db.Usuarios.AnyAsync(u => u.NombreUsuario.ToLower() == usuarioFinal.ToLower()))
        {
            if (!string.IsNullOrWhiteSpace(Input.Usuario))
            {
                ModelState.AddModelError("Input.Usuario", "Ese nombre de usuario ya está en uso. Elige otro.");
                return Page();
            }
            usuarioFinal = $"{baseUsuario}{sufijo++}";
        }

        var nuevoUsuario = new Usuario
        {
            NombreCompleto = Input.NombreCompleto.Trim(),
            NombreUsuario = usuarioFinal,
            Email = emailLimpio,
            Contrasena = SeguridadPassword.Hashear(Input.Contrasena),
            Rol = RolUsuario.Cliente,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        _db.Usuarios.Add(nuevoUsuario);
        await _db.SaveChangesAsync();

        var tokenCliente = new TokenAcceso
        {
            Token = $"cli_tienda_{Guid.NewGuid():N}",
            UsuarioId = nuevoUsuario.Id,
            Rol = RolUsuario.Cliente,
            TipoCredencial = TokenAcceso.CredencialCliente,
            PermisosAsignados = TokenAcceso.PermisosClienteDefault,
            ClaveFirma = null,
            Descripcion = $"Token estándar de cliente {nuevoUsuario.Email}",
            Activo = true,
            FechaCreacion = DateTime.Now
        };
        _db.TokensAcceso.Add(tokenCliente);
        await _db.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, nuevoUsuario.Id.ToString()),
            new(ClaimTypes.Name, nuevoUsuario.Email),
            new(ClaimTypes.Email, nuevoUsuario.Email),
            new("NombreCompleto", nuevoUsuario.NombreCompleto),
            new("TokenAcceso", tokenCliente.Token),
            new("TipoCredencial", tokenCliente.TipoCredencial),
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

        TempData["Success"] = $"¡Cuenta creada con éxito, {nuevoUsuario.NombreCompleto}! Ya puedes armar tu orden.";
        return RedirectToPage("/Index");
    }
}
