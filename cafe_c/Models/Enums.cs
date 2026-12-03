using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CafeC.Models;

/// <summary>
/// Estado operativo de un equipo de la cafetería.
/// </summary>
public enum EstadoEquipo
{
    [Display(Name = "Operativo")]
    Operativo = 0,

    [Display(Name = "En Mantenimiento")]
    EnMantenimiento = 1,

    [Display(Name = "Fuera de Servicio")]
    FueraDeServicio = 2
}

/// <summary>
/// Clasificación del mantenimiento realizado a un equipo.
/// </summary>
public enum TipoMantenimiento
{
    [Display(Name = "Preventivo")]
    Preventivo = 0,

    [Display(Name = "Correctivo")]
    Correctivo = 1,

    [Display(Name = "Inspección")]
    Inspeccion = 2,

    [Display(Name = "Calibración")]
    Calibracion = 3
}

/// <summary>
/// Estado de un pedido realizado en la tienda.
/// </summary>
public enum EstadoPedido
{
    [Display(Name = "Pendiente")]
    Pendiente = 0,

    [Display(Name = "En Preparación")]
    EnPreparacion = 1,

    [Display(Name = "Entregado")]
    Entregado = 2,

    [Display(Name = "Cancelado")]
    Cancelado = 3
}

/// <summary>
/// Método de pago seleccionado por el cliente en el carrito.
/// </summary>
public enum MetodoPago
{
    [Display(Name = "Efectivo en caja")]
    Efectivo = 0,

    [Display(Name = "Nequi / Daviplata")]
    NequiDaviplata = 1,

    [Display(Name = "Tarjeta débito o crédito")]
    Tarjeta = 2
}

public static class EnumDisplayExtensions
{
    /// <summary>Obtiene el nombre visible definido con [Display(Name = "...")].</summary>
    public static string ToDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? value.ToString();
    }
}

public static class EstadoEquipoExtensions
{
    /// <summary>Clase de Bootstrap usada por los badges de estado.</summary>
    public static string BadgeClass(this EstadoEquipo estado) => estado switch
    {
        EstadoEquipo.Operativo => "badge-state badge-state--ok",
        EstadoEquipo.EnMantenimiento => "badge-state badge-state--warn",
        EstadoEquipo.FueraDeServicio => "badge-state badge-state--danger",
        _ => "badge-state"
    };

    /// <summary>Icono FontAwesome asociado al estado.</summary>
    public static string IconClass(this EstadoEquipo estado) => estado switch
    {
        EstadoEquipo.Operativo => "fa-solid fa-circle-check",
        EstadoEquipo.EnMantenimiento => "fa-solid fa-screwdriver-wrench",
        EstadoEquipo.FueraDeServicio => "fa-solid fa-triangle-exclamation",
        _ => "fa-solid fa-circle-info"
    };
}

public static class TipoMantenimientoExtensions
{
    public static string BadgeClass(this TipoMantenimiento tipo) => tipo switch
    {
        TipoMantenimiento.Preventivo => "type-badge type-badge--preventivo",
        TipoMantenimiento.Correctivo => "type-badge type-badge--correctivo",
        TipoMantenimiento.Inspeccion => "type-badge type-badge--inspeccion",
        TipoMantenimiento.Calibracion => "type-badge type-badge--calibracion",
        _ => "type-badge"
    };
}

public static class EstadoPedidoExtensions
{
    public static string BadgeClass(this EstadoPedido estado) => estado switch
    {
        EstadoPedido.Pendiente => "badge-state badge-state--warn",
        EstadoPedido.EnPreparacion => "type-badge type-badge--calibracion",
        EstadoPedido.Entregado => "badge-state badge-state--ok",
        EstadoPedido.Cancelado => "badge-state badge-state--danger",
        _ => "badge-state"
    };
}
