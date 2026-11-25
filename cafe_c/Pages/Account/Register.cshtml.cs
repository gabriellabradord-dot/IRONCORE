using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CafeC.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? Mensaje { get; private set; }

    public class InputModel
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [MinLength(5, ErrorMessage = "La contraseña debe tener al menos 5 caracteres.")]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var usuario = (Input.Usuario ?? string.Empty).Trim();
        var contrasena = Input.Contrasena ?? string.Empty;

        // Registro simplificado: solo existe la cuenta de administrador.
        if (string.Equals(usuario, "admin", StringComparison.Ordinal) && contrasena == "12345")
        {
            Mensaje = "Cuenta de administrador verificada. Ya puedes iniciar sesión.";
            return Page();
        }

        ModelState.AddModelError(string.Empty, "El registro público está deshabilitado. Usa la cuenta de administrador proporcionada.");
        return Page();
    }
}
