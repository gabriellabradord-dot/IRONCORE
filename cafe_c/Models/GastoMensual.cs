using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeC.Models;

/// <summary>
/// Registro de gasto operativo mensual de la cafetería virtual.
/// </summary>
public class GastoMensual
{
    public int Id { get; set; }

    [Display(Name = "Año")]
    [Range(2020, 2100)]
    public int Anio { get; set; } = DateTime.Today.Year;

    [Display(Name = "Mes")]
    [Range(1, 12)]
    public int Mes { get; set; } = DateTime.Today.Month;

    [Display(Name = "Concepto")]
    [Required(ErrorMessage = "El concepto del gasto es obligatorio.")]
    [StringLength(140, MinimumLength = 3, ErrorMessage = "El concepto debe tener entre 3 y 140 caracteres.")]
    public string Concepto { get; set; } = string.Empty;

    [Display(Name = "Categoría de gasto")]
    public CategoriaGasto CategoriaGasto { get; set; } = CategoriaGasto.MateriaPrima;

    [Display(Name = "Proveedor")]
    [StringLength(100)]
    public string? Proveedor { get; set; }

    [Display(Name = "Monto (COP)")]
    [Range(500, 500000000, ErrorMessage = "El monto debe ser mayor a $ 500 COP.")]
    public decimal MontoCop { get; set; }

    [Display(Name = "Pagado")]
    public bool Pagado { get; set; } = true;

    [Display(Name = "Fecha")]
    public string FechaGasto { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");

    [Display(Name = "Observaciones")]
    [StringLength(240)]
    public string? Observaciones { get; set; }

    [NotMapped]
    public string MontoFormateado => MontoCop.ToCop();
}
