using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Producto disponible en el menú y tienda de la cafetería (precios en COP).
/// </summary>
public class Producto
{
    public int Id { get; set; }

    [Display(Name = "Nombre del producto")]
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(600, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 600 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Display(Name = "Precio (COP)")]
    [Required(ErrorMessage = "El precio en COP es obligatorio.")]
    [Range(500, 5000000, ErrorMessage = "El precio debe estar entre $ 500 y $ 5.000.000 COP.")]
    public decimal PrecioCop { get; set; }

    [Display(Name = "Stock disponible")]
    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, 10000, ErrorMessage = "El stock debe estar entre 0 y 10.000 unidades.")]
    public int Stock { get; set; } = 25;

    [Display(Name = "Disponible en catálogo")]
    public bool Disponible { get; set; } = true;

    [Display(Name = "Producto destacado")]
    public bool Destacado { get; set; }

    [Display(Name = "Imagen (URL)")]
    [Url(ErrorMessage = "Ingresa una URL válida (debe iniciar con http:// o https://).")]
    [StringLength(500, ErrorMessage = "La URL no puede superar los 500 caracteres.")]
    public string? ImagenUrl { get; set; }

    [Display(Name = "Categoría")]
    [Required(ErrorMessage = "Debes seleccionar una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría válida.")]
    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

    [NotMapped]
    public string ImagenUrlOrDefault =>
        string.IsNullOrWhiteSpace(ImagenUrl)
            ? "https://images.unsplash.com/photo-1509042239860-f550ce710b93?auto=format&fit=crop&w=900&q=80"
            : ImagenUrl;

    [NotMapped]
    public string PrecioFormateado => PrecioCop.ToCop();

    [NotMapped]
    public bool EstaDisponible => Disponible && Stock > 0;
}
