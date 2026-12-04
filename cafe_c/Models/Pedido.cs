using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Pedido registrado en la cola del Administrador únicamente después de que el cliente
/// confirma su OrdenCliente (conectado por OrdenClienteId).
/// </summary>
public class Pedido
{
    public int Id { get; set; }

    public int OrdenClienteId { get; set; }
    public OrdenCliente? OrdenCliente { get; set; }

    public int NumeroLlegada { get; set; }

    [Required]
    [StringLength(24)]
    public string Codigo { get; set; } = string.Empty;

    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public int? RepartidorId { get; set; }
    public Repartidor? Repartidor { get; set; }

    [Display(Name = "Nombre del cliente")]
    [Required(ErrorMessage = "Ingresa tu nombre para preparar la orden.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string NombreCliente { get; set; } = string.Empty;

    [Display(Name = "Teléfono de contacto")]
    [StringLength(25)]
    public string? TelefonoContacto { get; set; }

    [Display(Name = "Modalidad de entrega")]
    [Required]
    public ModalidadEntrega ModalidadEntrega { get; set; } = ModalidadEntrega.Domicilio;

    [Display(Name = "Dirección de entrega")]
    [Required(ErrorMessage = "Indica la dirección de entrega.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "La dirección debe tener entre 2 y 120 caracteres.")]
    public string MesaODireccion { get; set; } = string.Empty;

    [Display(Name = "Método de pago")]
    [Required]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;

    [Required]
    [StringLength(30)]
    public string EstadoPago { get; set; } = "pago-contra-entrega";

    public bool PagoConfirmado { get; set; }

    [Display(Name = "Petición especial (máx. 120 caracteres)")]
    [StringLength(120, ErrorMessage = "La petición especial no puede superar los 120 caracteres.")]
    public string? PeticionEspecial { get; set; }

    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    public decimal SubtotalPanaderiaCop { get; set; }
    public decimal SubtotalBebidasCop { get; set; }
    public decimal SubtotalCafeGranoCop { get; set; }
    public decimal ImpuestoCop { get; set; }
    public decimal TotalCop { get; set; }

    [StringLength(260)]
    public string? ComprobanteGeneradoRuta { get; set; }

    [StringLength(260)]
    public string? ComprobanteAnexadoRuta { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime? FechaAceptacion { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public DateTime? FechaEnvio { get; set; }

    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    public ICollection<NotificacionPedido> Notificaciones { get; set; } = new List<NotificacionPedido>();

    [NotMapped]
    public string TotalFormateado => TotalCop.ToCop();

    [NotMapped]
    public bool TieneComprobanteListoParaCliente =>
        (Estado == EstadoPedido.Enviado || Estado == EstadoPedido.Entregado) &&
        (!string.IsNullOrWhiteSpace(ComprobanteAnexadoRuta) || !string.IsNullOrWhiteSpace(ComprobanteGeneradoRuta) || RepartidorId.HasValue);
}
