using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Pedido confirmado por un cliente desde el carrito de la cafetería.
/// </summary>
public class Pedido
{
    public int Id { get; set; }

    [Display(Name = "Código de pedido")]
    [Required]
    [StringLength(24)]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Nombre del cliente")]
    [Required(ErrorMessage = "Ingresa tu nombre para preparar el pedido.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string NombreCliente { get; set; } = string.Empty;

    [Display(Name = "Mesa o dirección de entrega")]
    [Required(ErrorMessage = "Indica la mesa o dirección de entrega.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "La ubicación debe tener entre 2 y 120 caracteres.")]
    public string MesaODireccion { get; set; } = string.Empty;

    [Display(Name = "Método de pago")]
    [Required(ErrorMessage = "Selecciona un método de pago.")]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;

    [Display(Name = "Notas adicionales")]
    [StringLength(300, ErrorMessage = "Las notas no pueden superar los 300 caracteres.")]
    public string? Notas { get; set; }

    [Display(Name = "Estado del pedido")]
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    [Display(Name = "Total (COP)")]
    public decimal TotalCop { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

    [NotMapped]
    public string TotalFormateado => TotalCop.ToCop();
}
