using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Item perteneciente a una de las 3 secciones (panaderia, bebidas, cafe-grano) dentro de una orden.
/// </summary>
public class DetallePedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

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

    [StringLength(120, ErrorMessage = "El comentario no puede superar los 120 caracteres.")]
    public string? ComentarioItem { get; set; }

    public decimal PrecioUnitarioCop { get; set; }

    [Range(1, 100)]
    public int Cantidad { get; set; }

    [NotMapped]
    public decimal SubtotalCop => PrecioUnitarioCop * Cantidad;

    [NotMapped]
    public string SubtotalFormateado => SubtotalCop.ToCop();
}
