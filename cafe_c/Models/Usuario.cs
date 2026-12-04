using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Cuenta registrada en la tabla Usuarios (administradores y clientes de la cafetería virtual).
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 40 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Display(Name = "Correo electrónico")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [StringLength(120)]
    public string? Email { get; set; }

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(120, MinimumLength = 4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Rol")]
    public RolUsuario Rol { get; set; } = RolUsuario.Cliente;

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    public ICollection<TokenAcceso> Tokens { get; set; } = new List<TokenAcceso>();

    [NotMapped]
    public string Iniciales => string.IsNullOrWhiteSpace(NombreCompleto)
        ? "US"
        : string.Concat(NombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(p => char.ToUpperInvariant(p[0])));
}
