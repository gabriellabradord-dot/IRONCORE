using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Notificación enviada a la sección "Proceso del Pedido" del cliente cuando el administrador
/// acepta, confirma o envía su orden.
/// </summary>
public class NotificacionPedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [Required]
    [StringLength(24)]
    public string CodigoPedido { get; set; } = string.Empty;

    /// <summary>Etapa que disparó el aviso: Aceptada, Confirmada o Enviada.</summary>
    [Required]
    [StringLength(20)]
    public string Etapa { get; set; } = "Aceptada";

    [Required]
    [StringLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Mensaje { get; set; } = string.Empty;

    public bool Leida { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
