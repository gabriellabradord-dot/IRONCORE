using System.Text.Json;
using CafeC.Models;

namespace CafeC.Services;

public sealed class CarritoItem
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal PrecioUnitarioCop { get; set; }
    public int Cantidad { get; set; }
    public int StockDisponible { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;

    public decimal SubtotalCop => PrecioUnitarioCop * Cantidad;
    public string PrecioUnitarioFormateado => PrecioUnitarioCop.ToCop();
    public string SubtotalFormateado => SubtotalCop.ToCop();
}

/// <summary>
/// Gestiona el carrito de compras en la sesión HTTP del visitante.
/// </summary>
public class CarritoService
{
    public const string SessionKey = "CafeCore.Carrito.Items";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CarritoService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public List<CarritoItem> ObtenerItems()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return new List<CarritoItem>();
        }

        var json = session.GetString(SessionKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<CarritoItem>();
        }

        return JsonSerializer.Deserialize<List<CarritoItem>>(json, JsonOptions) ?? new List<CarritoItem>();
    }

    public int ContarUnidades() => ObtenerItems().Sum(i => i.Cantidad);

    public decimal CalcularTotalCop() => ObtenerItems().Sum(i => i.SubtotalCop);

    public (bool Agregado, string Mensaje) Agregar(Producto producto, int cantidad = 1)
    {
        if (!producto.Disponible || producto.Stock <= 0)
        {
            return (false, $"«{producto.Nombre}» no tiene stock disponible en este momento.");
        }

        var cantidadSolicitada = Math.Max(1, cantidad);
        var items = ObtenerItems();
        var existente = items.FirstOrDefault(i => i.ProductoId == producto.Id);

        if (existente is null)
        {
            var cantidadFinal = Math.Min(cantidadSolicitada, producto.Stock);
            items.Add(new CarritoItem
            {
                ProductoId = producto.Id,
                Nombre = producto.Nombre,
                Categoria = producto.Categoria?.Nombre ?? "Cafetería",
                PrecioUnitarioCop = producto.PrecioCop,
                Cantidad = cantidadFinal,
                StockDisponible = producto.Stock,
                ImagenUrl = producto.ImagenUrlOrDefault
            });
            GuardarItems(items);

            if (cantidadFinal < cantidadSolicitada)
            {
                return (true, $"Se agregaron {cantidadFinal} unidades de «{producto.Nombre}» (límite de stock disponible).");
            }

            return (true, $"«{producto.Nombre}» se agregó al carrito.");
        }

        var nuevaCantidad = Math.Min(existente.Cantidad + cantidadSolicitada, producto.Stock);
        existente.Cantidad = nuevaCantidad;
        existente.PrecioUnitarioCop = producto.PrecioCop;
        existente.StockDisponible = producto.Stock;
        existente.Nombre = producto.Nombre;
        existente.ImagenUrl = producto.ImagenUrlOrDefault;
        GuardarItems(items);

        return (true, $"Carrito actualizado: {nuevaCantidad} × «{producto.Nombre}».");
    }

    public void ActualizarCantidad(int productoId, int cantidad)
    {
        var items = ObtenerItems();
        var existente = items.FirstOrDefault(i => i.ProductoId == productoId);
        if (existente is null)
        {
            return;
        }

        if (cantidad <= 0)
        {
            items.Remove(existente);
        }
        else
        {
            existente.Cantidad = existente.StockDisponible > 0
                ? Math.Min(cantidad, existente.StockDisponible)
                : cantidad;
        }

        GuardarItems(items);
    }

    public void Eliminar(int productoId)
    {
        var items = ObtenerItems();
        items.RemoveAll(i => i.ProductoId == productoId);
        GuardarItems(items);
    }

    public void Vaciar()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.Remove(SessionKey);
    }

    private void GuardarItems(List<CarritoItem> items)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return;
        }

        session.SetString(SessionKey, JsonSerializer.Serialize(items, JsonOptions));
    }
}
