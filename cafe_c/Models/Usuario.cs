using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

public class Usuario
{
    public int Id { get; set; }

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 80 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Contraseña (hash)")]
    [Required]
    [StringLength(260)]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Rol")]
    public RolUsuario Rol { get; set; } = RolUsuario.Cliente;

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    public ICollection<OrdenCliente> OrdenesCliente { get; set; } = new List<OrdenCliente>();
    public ICollection<TokenAcceso> Tokens { get; set; } = new List<TokenAcceso>();
    public ICollection<NotificacionPedido> Notificaciones { get; set; } = new List<NotificacionPedido>();

    [NotMapped]
    public string Iniciales => string.IsNullOrWhiteSpace(NombreCompleto)
        ? "US"
        : string.Concat(NombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(p => char.ToUpperInvariant(p[0])));
}
