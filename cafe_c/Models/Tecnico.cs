using System.ComponentModel.DataAnnotations;

namespace CafeC.Models;

/// <summary>
/// Técnico responsable de ejecutar los mantenimientos.
/// </summary>
public class Tecnico
{
    public int Id { get; set; }

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "El nombre del técnico es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Especialidad")]
    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "La especialidad debe tener entre 3 y 60 caracteres.")]
    public string Especialidad { get; set; } = string.Empty;

    public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();

    /// <summary>Iniciales para el avatar generado en el listado.</summary>
    public string Iniciales => string.IsNullOrWhiteSpace(Nombre)
        ? "TX"
        : string.Concat(Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(p => char.ToUpperInvariant(p[0])));
}
