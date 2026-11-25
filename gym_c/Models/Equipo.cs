using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymC.Models;

/// <summary>
/// Máquina o implemento del gimnasio sujeto a mantenimiento.
/// </summary>
public class Equipo : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Nombre del equipo")]
    [Required(ErrorMessage = "El nombre del equipo es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Marca")]
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 60 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Display(Name = "Estado")]
    [Required(ErrorMessage = "Debes seleccionar un estado.")]
    public EstadoEquipo Estado { get; set; } = EstadoEquipo.Operativo;

    [Display(Name = "Fecha de adquisición")]
    [Required(ErrorMessage = "La fecha de adquisición es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime FechaAdquisicion { get; set; } = DateTime.Today;

    [Display(Name = "Imagen (URL)")]
    [Url(ErrorMessage = "Ingresa una URL válida (debe iniciar con http:// o https://).")]
    [StringLength(500, ErrorMessage = "La URL no puede superar los 500 caracteres.")]
    public string? ImagenUrl { get; set; }

    public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();

    /// <summary>URL de respaldo cuando el equipo no tiene imagen o la imagen falla.</summary>
    [NotMapped]
    public string ImagenUrlOrDefault =>
        string.IsNullOrWhiteSpace(ImagenUrl)
            ? "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?auto=format&fit=crop&w=900&q=80"
            : ImagenUrl;

    [NotMapped]
    public string Iniciales => string.IsNullOrWhiteSpace(Nombre)
        ? "GY"
        : string.Concat(Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(p => char.ToUpperInvariant(p[0])));

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaAdquisicion > DateTime.Today)
        {
            yield return new ValidationResult(
                "La fecha de adquisición no puede ser futura.",
                new[] { nameof(FechaAdquisicion) });
        }

        if (FechaAdquisicion < new DateTime(1980, 1, 1))
        {
            yield return new ValidationResult(
                "La fecha de adquisición parece inválida (anterior a 1980).",
                new[] { nameof(FechaAdquisicion) });
        }
    }
}
