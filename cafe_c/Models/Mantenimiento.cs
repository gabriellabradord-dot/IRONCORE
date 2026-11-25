using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Registro de mantenimiento aplicado a un equipo.
/// Regla de negocio: un equipo no puede tener dos mantenimientos en la misma fecha.
/// </summary>
public class Mantenimiento
{
    public int Id { get; set; }

    [Display(Name = "Equipo")]
    [Required(ErrorMessage = "Debes seleccionar un equipo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un equipo válido.")]
    public int EquipoId { get; set; }

    public Equipo? Equipo { get; set; }

    [Display(Name = "Fecha del mantenimiento")]
    [Required(ErrorMessage = "La fecha del mantenimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Display(Name = "Tipo de mantenimiento")]
    [Required(ErrorMessage = "Debes seleccionar el tipo de mantenimiento.")]
    public TipoMantenimiento Tipo { get; set; } = TipoMantenimiento.Preventivo;

    [Display(Name = "Descripción del trabajo")]
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Display(Name = "Técnico responsable")]
    [Required(ErrorMessage = "Debes asignar un técnico.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un técnico válido.")]
    public int TecnicoId { get; set; }

    public Tecnico? Tecnico { get; set; }

    [NotMapped]
    public string FechaCorta => Fecha.ToString("dd MMM yyyy");
}
