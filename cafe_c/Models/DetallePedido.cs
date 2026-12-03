using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Línea de producto incluida dentro de un pedido.
/// </summary>
public class DetallePedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public Pedido? Pedido { get; set; }

    public int? ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Required]
    [StringLength(100)]
    public string NombreProducto { get; set; } = string.Empty;

    public decimal PrecioUnitarioCop { get; set; }

    [Range(1, 100)]
    public int Cantidad { get; set; }

    [NotMapped]
    public decimal SubtotalCop => PrecioUnitarioCop * Cantidad;

    [NotMapped]
    public string SubtotalFormateado => SubtotalCop.ToCop();
}
