using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Inventario de marcas de café en grano (en minúsculas y sin caracteres especiales).
/// </summary>
public class StockMarcaCafe
{
    public int Id { get; set; }

    [Display(Name = "Marca de café (minúsculas sin especiales)")]
    [Required(ErrorMessage = "La marca de café es obligatoria.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 80 caracteres.")]
    [MinusculasSinEspeciales]
    public string Marca { get; set; } = string.Empty;

    [Display(Name = "Origen (minúsculas sin especiales)")]
    [Required(ErrorMessage = "El origen es obligatorio.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El origen debe tener entre 2 y 60 caracteres.")]
    [MinusculasSinEspeciales]
    public string Origen { get; set; } = string.Empty;

    [Display(Name = "Tipo de tostión")]
    [Required]
    [StringLength(30)]
    public string TipoTostion { get; set; } = "media";

    [Display(Name = "Stock (kg)")]
    [Range(0, 10000, ErrorMessage = "El stock en kilos debe ser mayor o igual a 0.")]
    public decimal StockKilos { get; set; }

    [Display(Name = "Bolsas disponibles")]
    [Range(0, 100000, ErrorMessage = "Las bolsas disponibles deben ser 0 o más.")]
    public int BolsasDisponibles { get; set; }

    [Display(Name = "Costo por kilo (COP)")]
    [Range(1000, 2000000, ErrorMessage = "Ingresa un costo válido en COP.")]
    public decimal CostoKiloCop { get; set; }

    public bool Disponible { get; set; } = true;

    public DateTime UltimaReposicion { get; set; } = DateTime.Now;

    [NotMapped]
    public decimal ValorInventarioCop => StockKilos * CostoKiloCop;

    [NotMapped]
    public string CostoKiloFormateado => CostoKiloCop.ToCop();

    [NotMapped]
    public string ValorInventarioFormateado => ValorInventarioCop.ToCop();
}
