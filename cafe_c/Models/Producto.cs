using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Item disponible en las 3 secciones de la cafetería (panaderia, bebidas, cafe-grano).
/// Nombre estrictamente en minúsculas y sin caracteres especiales.
/// </summary>
public class Producto
{
    public int Id { get; set; }

    [Display(Name = "Sección")]
    [Required]
    [StringLength(20)]
    public string Seccion { get; set; } = "bebidas";

    [Display(Name = "Subtipo")]
    [Required]
    [StringLength(20)]
    public string Subtipo { get; set; } = "caliente";

    [Display(Name = "Nombre del item (minúsculas sin caracteres especiales)")]
    [Required(ErrorMessage = "El nombre del item es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [MinusculasSinEspeciales]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(600, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 600 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Display(Name = "Sabores disponibles (separados por |)")]
    [StringLength(300)]
    public string? SaboresDisponibles { get; set; }

    [Display(Name = "Precio base (COP)")]
    [Required(ErrorMessage = "El precio en COP es obligatorio.")]
    [Range(500, 5000000, ErrorMessage = "El precio debe estar entre $ 500 y $ 5.000.000 COP.")]
    public decimal PrecioCop { get; set; }

    [Display(Name = "Stock disponible")]
    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, 10000, ErrorMessage = "El stock debe estar entre 0 y 10.000 unidades.")]
    public int Stock { get; set; } = 25;

    [Display(Name = "Disponible en catálogo")]
    public bool Disponible { get; set; } = true;

    [Display(Name = "Destacado")]
    public bool Destacado { get; set; }

    [Display(Name = "Mostrar en carrusel de especiales/combos")]
    public bool EsComboEspecial { get; set; }

    [Display(Name = "Imagen (URL)")]
    [Url(ErrorMessage = "Ingresa una URL válida (debe iniciar con http:// o https://).")]
    [StringLength(500)]
    public string? ImagenUrl { get; set; }

    [Display(Name = "Categoría")]
    [Required(ErrorMessage = "Debes seleccionar una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría válida.")]
    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

    [NotMapped]
    public bool EsPan => string.Equals(Seccion, "panaderia", StringComparison.OrdinalIgnoreCase)
                         && string.Equals(Subtipo, "pan", StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public IReadOnlyList<string> ListaSabores =>
        string.IsNullOrWhiteSpace(SaboresDisponibles)
            ? new[] { "tradicional de la casa", "especial del barista" }
            : SaboresDisponibles
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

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
