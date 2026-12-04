using System.Text.Json;
using CafeC.Models;

namespace CafeC.Services;

public sealed class CarritoItem
{
    public string LineaId { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public int ProductoId { get; set; }
    public string Seccion { get; set; } = "bebidas";
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? Configuracion { get; set; }
    public string? ComentarioItem { get; set; }
    public decimal PrecioUnitarioCop { get; set; }
    public int Cantidad { get; set; }
    public int StockDisponible { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;

    public decimal SubtotalCop => PrecioUnitarioCop * Cantidad;
    public string PrecioUnitarioFormateado => PrecioUnitarioCop.ToCop();
    public string SubtotalFormateado => SubtotalCop.ToCop();
}

/// <summary>
/// Gestiona "La Orden" del comprador en sesión HTTP, agrupando por las 3 secciones
/// (panaderia, bebidas, cafe-grano) y calculando subtotales más impuesto (8%).
/// </summary>
public class CarritoService
{
    public const string SessionKey = "CafeCore.Orden.Items";
    public const decimal TasaImpuesto = 0.08m;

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

    public List<CarritoItem> ObtenerPorSeccion(string seccion) =>
        ObtenerItems()
            .Where(i => string.Equals(i.Seccion, seccion, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public int ContarUnidades() => ObtenerItems().Sum(i => i.Cantidad);

    public decimal CalcularSubtotalSeccionCop(string seccion) =>
        ObtenerPorSeccion(seccion).Sum(i => i.SubtotalCop);

    public decimal CalcularTotalCop() => ObtenerItems().Sum(i => i.SubtotalCop);

    public decimal CalcularImpuestoCop() =>
        Math.Round(CalcularTotalCop() * TasaImpuesto, 0, MidpointRounding.AwayFromZero);

    public decimal CalcularTotalConImpuestoCop() =>
        CalcularTotalCop() + CalcularImpuestoCop();

    public (bool Agregado, string Mensaje) Agregar(Producto producto, int cantidad = 1) =>
        AgregarPersonalizado(producto, cantidad, 0m, null, null);

    public (bool Agregado, string Mensaje) AgregarPersonalizado(
        Producto producto,
        int cantidad,
        decimal recargoUnitarioCop,
        string? configuracion,
        string? comentarioItem)
    {
        if (!producto.Disponible || producto.Stock <= 0)
        {
            return (false, $"«{producto.Nombre}» no tiene stock disponible en este momento.");
        }

        var cantidadSolicitada = Math.Max(1, cantidad);
        var configLimpia = string.IsNullOrWhiteSpace(configuracion) ? null : configuracion.Trim();
        var comentarioLimpio = string.IsNullOrWhiteSpace(comentarioItem)
            ? null
            : comentarioItem.Trim();

        if (comentarioLimpio is not null && comentarioLimpio.Length > 120)
        {
            comentarioLimpio = comentarioLimpio[..120];
        }

        var precioUnitarioFinal = Math.Max(500m, producto.PrecioCop + recargoUnitarioCop);
        var seccion = string.IsNullOrWhiteSpace(producto.Seccion) ? "bebidas" : producto.Seccion.ToLowerInvariant();

        var items = ObtenerItems();
        var totalMismoProductoEnOrden = items
            .Where(i => i.ProductoId == producto.Id)
            .Sum(i => i.Cantidad);

        var cupoRestante = producto.Stock - totalMismoProductoEnOrden;
        if (cupoRestante <= 0)
        {
            return (false, $"Ya alcanzaste el stock disponible ({producto.Stock} uds) de «{producto.Nombre}» en tu orden.");
        }

        var cantidadFinal = Math.Min(cantidadSolicitada, cupoRestante);

        var existente = items.FirstOrDefault(i =>
            i.ProductoId == producto.Id &&
            string.Equals(i.Configuracion, configLimpia, StringComparison.Ordinal) &&
            string.Equals(i.ComentarioItem, comentarioLimpio, StringComparison.Ordinal) &&
            i.PrecioUnitarioCop == precioUnitarioFinal);

        if (existente is null)
        {
            items.Add(new CarritoItem
            {
                LineaId = Guid.NewGuid().ToString("N")[..10],
                ProductoId = producto.Id,
                Seccion = seccion,
                Nombre = TextoNormalizador.NormalizarMinusculasSinEspeciales(producto.Nombre),
                Categoria = producto.Categoria?.Nombre ?? seccion,
                Configuracion = configLimpia,
                ComentarioItem = comentarioLimpio,
                PrecioUnitarioCop = precioUnitarioFinal,
                Cantidad = cantidadFinal,
                StockDisponible = producto.Stock,
                ImagenUrl = producto.ImagenUrlOrDefault
            });
        }
        else
        {
            existente.Cantidad += cantidadFinal;
            existente.StockDisponible = producto.Stock;
        }

        GuardarItems(items);
        return (true, $"Se añadió {cantidadFinal} × «{producto.Nombre}» a tu orden.");
    }

    public void ActualizarCantidad(int productoId, int cantidad)
    {
        var items = ObtenerItems();
        var existente = items.FirstOrDefault(i => i.ProductoId == productoId);
        if (existente is null) return;
        ActualizarInterno(items, existente, cantidad);
    }

    public void ActualizarCantidadLinea(string lineaId, int cantidad)
    {
        var items = ObtenerItems();
        var existente = items.FirstOrDefault(i => i.LineaId == lineaId);
        if (existente is null) return;
        ActualizarInterno(items, existente, cantidad);
    }

    private void ActualizarInterno(List<CarritoItem> items, CarritoItem item, int cantidad)
    {
        if (cantidad <= 0)
        {
            items.Remove(item);
        }
        else
        {
            item.Cantidad = item.StockDisponible > 0
                ? Math.Min(cantidad, item.StockDisponible)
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

    public void EliminarLinea(string lineaId)
    {
        var items = ObtenerItems();
        items.RemoveAll(i => i.LineaId == lineaId);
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
        session?.SetString(SessionKey, JsonSerializer.Serialize(items, JsonOptions));
    }
}
