using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Token almacenado en TokensAcceso con diferenciación explícita entre Administrador
/// (ADMIN_PRIVILEGIADO + ClaveFirma) y Cliente normal (CLIENTE_TIENDA, sin ClaveFirma).
/// </summary>
public class TokenAcceso
{
    public const string CredencialAdmin = "ADMIN_PRIVILEGIADO";
    public const string CredencialCliente = "CLIENTE_TIENDA";
    public const string PermisosAdminDefault = "PANEL_ADMIN|ORDENES_PENDIENTES|ACEPTAR_CONFIRMAR_ENVIAR|GASTOS_MENSUALES|STOCK_CAFE";
    public const string PermisosClienteDefault = "ARMAR_ORDEN|PROCESO_PEDIDO|DESCARGAR_COMPROBANTE";
    public const string SelloAdminDefault = "ADM-SEAL-CAFECORE-2026";

    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Token { get; set; } = string.Empty;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public RolUsuario Rol { get; set; } = RolUsuario.Cliente;

    [Required]
    [StringLength(40)]
    public string TipoCredencial { get; set; } = CredencialCliente;

    [Required]
    [StringLength(240)]
    public string PermisosAsignados { get; set; } = PermisosClienteDefault;

    [StringLength(120)]
    public string? ClaveFirma { get; set; }

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public DateTime? FechaExpiracion { get; set; }
}
