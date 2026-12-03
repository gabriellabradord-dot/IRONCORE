using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace CafeC.Models;

/// <summary>
/// Categoría del catálogo de la cafetería.
/// </summary>
public class Categoria
{
    public int Id { get; set; }

    [Display(Name = "Nombre de la categoría")]
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "La categoría debe tener entre 3 y 60 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "El identificador URL (slug) es obligatorio.")]
    [StringLength(80, ErrorMessage = "El slug no puede superar los 80 caracteres.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    [StringLength(220, ErrorMessage = "La descripción no puede superar los 220 caracteres.")]
    public string? Descripcion { get; set; }

    [Display(Name = "Icono FontAwesome")]
    [StringLength(60, ErrorMessage = "El icono no puede superar los 60 caracteres.")]
    public string Icono { get; set; } = "fa-solid fa-mug-hot";

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();

    public static string GenerarSlug(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return "categoria";
        }

        var normalizado = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalizado.Length);
        var guionPendiente = false;

        foreach (var c in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                if (guionPendiente && sb.Length > 0)
                {
                    sb.Append('-');
                }
                sb.Append(c);
                guionPendiente = false;
            }
            else
            {
                guionPendiente = true;
            }
        }

        return sb.Length > 0 ? sb.ToString() : "categoria";
    }
}
