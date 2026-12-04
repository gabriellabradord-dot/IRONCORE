using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Repartidor (delivery) perteneciente a la flota de 10 deliveries de la cafetería virtual.
/// </summary>
public class Repartidor
{
    public int Id { get; set; }

    [Required]
    [StringLength(16)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(25)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Vehiculo { get; set; } = string.Empty;

    public bool Disponible { get; set; } = true;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
