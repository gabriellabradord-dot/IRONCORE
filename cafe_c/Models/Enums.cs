using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CafeC.Models;

public enum RolUsuario
{
    [Display(Name = "Cliente")]
    Cliente = 0,

    [Display(Name = "Administrador")]
    Administrador = 1
}

public enum ModalidadEntrega
{
    [Display(Name = "Consumo en mesa")]
    EnMesa = 0,

    [Display(Name = "Para llevar (recoger en barra)")]
    ParaLlevar = 1,

    [Display(Name = "Domicilio")]
    Domicilio = 2
}

/// <summary>
/// Ciclo de vida completo: Pendiente -> Aceptada -> Confirmada -> Enviado -> Entregado / Cancelado.
/// </summary>
public enum EstadoPedido
{
    [Display(Name = "Orden Pendiente")]
    Pendiente = 0,

    [Display(Name = "Orden Aceptada")]
    Aceptada = 1,

    [Display(Name = "Orden Confirmada")]
    Confirmada = 2,

    [Display(Name = "Pedido Enviado")]
    Enviado = 3,

    [Display(Name = "Entregado")]
    Entregado = 4,

    [Display(Name = "Cancelado")]
    Cancelado = 5
}

public enum MetodoPago
{
    [Display(Name = "Efectivo (contra-entrega)")]
    Efectivo = 0,

    [Display(Name = "Nequi / Daviplata")]
    NequiDaviplata = 1,

    [Display(Name = "Tarjeta débito o crédito")]
    Tarjeta = 2
}

public enum CategoriaGasto
{
    [Display(Name = "Materia prima e insumos")]
    MateriaPrima = 0,

    [Display(Name = "Empaques y vasos")]
    Empaques = 1,

    [Display(Name = "Logística y deliveries")]
    LogisticaDelivery = 2,

    [Display(Name = "Servicios e internet")]
    Servicios = 3,

    [Display(Name = "Nómina y baristas")]
    Nomina = 4,

    [Display(Name = "Marketing digital")]
    Marketing = 5,

    [Display(Name = "Otros gastos")]
    Otros = 6
}

public static class EnumDisplayExtensions
{
    public static string ToDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? value.ToString();
    }
}

public static class EstadoPedidoExtensions
{
    public static string BadgeClass(this EstadoPedido estado) => estado switch
    {
        EstadoPedido.Pendiente => "badge-state badge-state--warn",
        EstadoPedido.Aceptada => "type-badge type-badge--calibracion",
        EstadoPedido.Confirmada => "type-badge type-badge--calibracion",
        EstadoPedido.Enviado => "badge-state badge-state--ok",
        EstadoPedido.Entregado => "badge-state badge-state--ok",
        EstadoPedido.Cancelado => "badge-state badge-state--danger",
        _ => "badge-state"
    };
}
