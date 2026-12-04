using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Token registrado en la tabla TokensAcceso para autorizar peticiones entrantes.
/// </summary>
public class TokenAcceso
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Token { get; set; } = string.Empty;

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public RolUsuario Rol { get; set; } = RolUsuario.Cliente;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public DateTime? FechaExpiracion { get; set; }
}
