using System.Security.Claims;
using System.Text.Json;
using CafeC.Data;
using CafeC.Models;
using Microsoft.EntityFrameworkCore;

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
/// Gestiona "La Orden" del cliente en sesión y sincroniza su tabla OrdenesCliente ('EnArmado')
/// sin tocar Pedidos hasta que el cliente confirme la orden para iniciar el pedido.
/// </summary>
public class CarritoService
{
    public const string SessionKey = "CafeCore.Orden.Items";
    public const string SessionClaveOrdenKey = "CafeCore.Orden.ClaveSesion";
    public const string MisPedidosSessionKey = "CafeCore.Orden.MisCodigos";
    public const string MisPedidosCookieName = "CafeCore.MisPedidos";
    public const decimal TasaImpuesto = 0.08m;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CafeDbContext? _db;

    public CarritoService(IHttpContextAccessor httpContextAccessor, CafeDbContext? db = null)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    public string ObtenerClaveSesionOrden()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return "sesion-local";
        }

        var existente = session.GetString(SessionClaveOrdenKey);
        if (!string.IsNullOrWhiteSpace(existente))
        {
            return existente;
        }

        var nueva = $"ord_{Guid.NewGuid():N}";
        session.SetString(SessionClaveOrdenKey, nueva);
        return nueva;
    }

    public void ReiniciarClaveSesionOrden()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.SetString(SessionClaveOrdenKey, $"ord_{Guid.NewGuid():N}");
    }

    public void RegistrarPedidoDelCliente(string codigoPedido)
    {
        if (string.IsNullOrWhiteSpace(codigoPedido)) return;

        var codigos = ObtenerCodigosPedidosSesion();
        if (!codigos.Contains(codigoPedido, StringComparer.OrdinalIgnoreCase))
        {
            codigos.Insert(0, codigoPedido.Trim().ToUpperInvariant());
        }

        var listaAcotada = codigos.Take(15).ToList();
        var serializado = string.Join(",", listaAcotada);

        var ctx = _httpContextAccessor.HttpContext;
        ctx?.Session.SetString(MisPedidosSessionKey, serializado);
        ctx?.Response.Cookies.Append(MisPedidosCookieName, serializado, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });
    }

    public List<string> ObtenerCodigosPedidosSesion()
    {
        var ctx = _httpContextAccessor.HttpContext;
        if (ctx is null) return new List<string>();

        var rawSesion = ctx.Session.GetString(MisPedidosSessionKey);
        var rawCookie = ctx.Request.Cookies.TryGetValue(MisPedidosCookieName, out var ck) ? ck : null;

        var unidos = $"{rawSesion},{rawCookie}"
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(c => c.ToUpperInvariant())
            .Distinct()
            .ToList();

        return unidos;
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
        SincronizarBorradorOrdenCliente(items);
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
        SincronizarBorradorOrdenCliente(items);
    }

    public void Eliminar(int productoId)
    {
        var items = ObtenerItems();
        items.RemoveAll(i => i.ProductoId == productoId);
        GuardarItems(items);
        SincronizarBorradorOrdenCliente(items);
    }

    public void EliminarLinea(string lineaId)
    {
        var items = ObtenerItems();
        items.RemoveAll(i => i.LineaId == lineaId);
        GuardarItems(items);
        SincronizarBorradorOrdenCliente(items);
    }

    public void Vaciar(bool limpiarBorradorBd = true)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.Remove(SessionKey);
        if (limpiarBorradorBd)
        {
            SincronizarBorradorOrdenCliente(new List<CarritoItem>());
        }
    }

    private void GuardarItems(List<CarritoItem> items)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.SetString(SessionKey, JsonSerializer.Serialize(items, JsonOptions));
    }

    /// <summary>
    /// Mantiene actualizada la tabla OrdenesCliente en estado 'EnArmado' mientras el cliente
    /// elige productos, sin insertar nada en Pedidos hasta que confirme la orden.
    /// </summary>
    private void SincronizarBorradorOrdenCliente(List<CarritoItem> items)
    {
        if (_db is null || _httpContextAccessor.HttpContext is null)
        {
            return;
        }

        try
        {
            var claveSesion = ObtenerClaveSesionOrden();
            int? usuarioId = null;
            var userClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userClaim, out var uid) && _db.Usuarios.Any(u => u.Id == uid))
            {
                usuarioId = uid;
            }

            var ordenActiva = _db.OrdenesCliente
                .Include(o => o.Detalles)
                .FirstOrDefault(o => o.ClaveSesion == claveSesion && o.EstadoOrden == "EnArmado");

            if (items.Count == 0)
            {
                if (ordenActiva is not null)
                {
                    _db.OrdenesCliente.Remove(ordenActiva);
                    _db.SaveChanges();
                }
                return;
            }

            var subPan = items.Where(i => i.Seccion == "panaderia").Sum(i => i.SubtotalCop);
            var subBeb = items.Where(i => i.Seccion == "bebidas").Sum(i => i.SubtotalCop);
            var subGra = items.Where(i => i.Seccion == "cafe-grano").Sum(i => i.SubtotalCop);
            var subTotal = subPan + subBeb + subGra;
            var impuesto = Math.Round(subTotal * TasaImpuesto, 0, MidpointRounding.AwayFromZero);

            if (ordenActiva is null)
            {
                ordenActiva = new OrdenCliente
                {
                    ClaveSesion = claveSesion,
                    UsuarioId = usuarioId,
                    EstadoOrden = "EnArmado"
                };
                _db.OrdenesCliente.Add(ordenActiva);
            }
            else
            {
                ordenActiva.UsuarioId = usuarioId ?? ordenActiva.UsuarioId;
                _db.DetallesOrdenCliente.RemoveRange(ordenActiva.Detalles);
                ordenActiva.Detalles.Clear();
            }

            ordenActiva.SubtotalPanaderiaCop = subPan;
            ordenActiva.SubtotalBebidasCop = subBeb;
            ordenActiva.SubtotalCafeGranoCop = subGra;
            ordenActiva.ImpuestoCop = impuesto;
            ordenActiva.TotalCop = subTotal + impuesto;
            ordenActiva.FechaActualizacion = DateTime.Now;

            foreach (var it in items)
            {
                ordenActiva.Detalles.Add(new DetalleOrdenCliente
                {
                    ProductoId = _db.Productos.Any(p => p.Id == it.ProductoId) ? it.ProductoId : null,
                    Seccion = it.Seccion,
                    NombreProducto = TextoNormalizador.NormalizarMinusculasSinEspeciales(it.Nombre),
                    Configuracion = it.Configuracion,
                    ComentarioItem = it.ComentarioItem,
                    PrecioUnitarioCop = it.PrecioUnitarioCop,
                    Cantidad = it.Cantidad
                });
            }

            _db.SaveChanges();
        }
        catch
        {
            // No interrumpir la sesión del navegador si ocurre un bloqueo momentáneo de escritura.
        }
    }
}
