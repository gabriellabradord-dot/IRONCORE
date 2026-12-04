using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Tabla de orden del cliente (OrdenesCliente). Mientras el cliente elige productos permanece
/// en 'EnArmado'; solo cuando confirma la orden para iniciar el pedido pasa a 'Confirmada'
/// y se conecta mediante FK con la tabla Pedidos (pedidos pendientes del administrador).
/// </summary>
public class OrdenCliente
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string ClaveSesion { get; set; } = string.Empty;

    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [Required]
    [StringLength(20)]
    public string EstadoOrden { get; set; } = "EnArmado";

    public decimal SubtotalPanaderiaCop { get; set; }
    public decimal SubtotalBebidasCop { get; set; }
    public decimal SubtotalCafeGranoCop { get; set; }
    public decimal ImpuestoCop { get; set; }
    public decimal TotalCop { get; set; }

    public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    public DateTime? FechaConfirmacion { get; set; }

    public Pedido? PedidoGenerado { get; set; }
    public ICollection<DetalleOrdenCliente> Detalles { get; set; } = new List<DetalleOrdenCliente>();
}

public class DetalleOrdenCliente
{
    public int Id { get; set; }

    public int OrdenClienteId { get; set; }
    public OrdenCliente? OrdenCliente { get; set; }

    public int? ProductoId { get; set; }
    public Producto? Producto { get; set; }

    [Required]
    [StringLength(20)]
    public string Seccion { get; set; } = "bebidas";

    [Required]
    [StringLength(100)]
    public string NombreProducto { get; set; } = string.Empty;

    [StringLength(240)]
    public string? Configuracion { get; set; }

    [StringLength(120)]
    public string? ComentarioItem { get; set; }

    public decimal PrecioUnitarioCop { get; set; }
    public int Cantidad { get; set; }
}
