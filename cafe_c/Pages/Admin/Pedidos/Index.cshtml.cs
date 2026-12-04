using System.Text;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Pedidos;

[Authorize(Policy = "AdminOnly")]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly ComprobantePdfService _pdfService;
    private readonly IWebHostEnvironment _env;

    public IndexModel(CafeDbContext db, ComprobantePdfService pdfService, IWebHostEnvironment env)
    {
        _db = db;
        _pdfService = pdfService;
        _env = env;
    }

    public IList<Pedido> OrdenesPendientes { get; private set; } = new List<Pedido>();
    public IList<Pedido> OrdenesAceptadas { get; private set; } = new List<Pedido>();
    public IList<Pedido> ProximosAEntrega { get; private set; } = new List<Pedido>();
    public IList<Pedido> OrdenesAEntregar { get; private set; } = new List<Pedido>();
    public IList<Pedido> OrdenesEnviadas { get; private set; } = new List<Pedido>();
    public IList<Repartidor> Repartidores { get; private set; } = new List<Repartidor>();

    public decimal VentasTotalesCop { get; private set; }

    public async Task OnGetAsync()
    {
        var todos = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Repartidor)
            .OrderByDescending(p => p.FechaCreacion)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        OrdenesPendientes = todos
            .Where(p => p.Estado == EstadoPedido.Pendiente)
            .OrderBy(p => p.NumeroLlegada)
            .ToList();

        OrdenesAceptadas = todos
            .Where(p => p.Estado == EstadoPedido.Aceptada)
            .OrderBy(p => p.NumeroLlegada)
            .ToList();

        ProximosAEntrega = todos
            .Where(p => p.Estado == EstadoPedido.Confirmada && p.RepartidorId is null)
            .OrderBy(p => p.NumeroLlegada)
            .ToList();

        OrdenesAEntregar = todos
            .Where(p => p.Estado == EstadoPedido.Confirmada && p.RepartidorId is not null)
            .OrderBy(p => p.NumeroLlegada)
            .ToList();

        OrdenesEnviadas = todos
            .Where(p => p.Estado == EstadoPedido.Enviado || p.Estado == EstadoPedido.Entregado)
            .Take(20)
            .ToList();

        Repartidores = await _db.Repartidores
            .AsNoTracking()
            .Where(r => r.Disponible)
            .OrderBy(r => r.Id)
            .ToListAsync();

        VentasTotalesCop = todos
            .Where(p => p.Estado != EstadoPedido.Cancelado)
            .Sum(p => p.TotalCop);
    }

    /// <summary>
    /// Paso 1: El Administrador ACEPTA la orden pendiente -> notifica al cliente ("Aceptada").
    /// </summary>
    public async Task<IActionResult> OnPostAceptarOrdenAsync(int pedidoId)
    {
        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Id == pedidoId);
        if (pedido is null || pedido.Estado != EstadoPedido.Pendiente)
        {
            TempData["Error"] = "La orden seleccionada no existe o ya fue aceptada.";
            return RedirectToPage();
        }

        pedido.Estado = EstadoPedido.Aceptada;
        pedido.FechaAceptacion = DateTime.Now;

        _db.NotificacionesPedido.Add(new NotificacionPedido
        {
            PedidoId = pedido.Id,
            UsuarioId = pedido.UsuarioId,
            CodigoPedido = pedido.Codigo,
            Etapa = "Aceptada",
            Titulo = "Orden aceptada por la cafetería",
            Mensaje = $"El administrador aceptó tu orden {pedido.Codigo} y nuestra barra comenzó a prepararla.",
            Leida = false,
            FechaCreacion = DateTime.Now
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = $"Orden {pedido.Codigo} aceptada. Se envió notificación al cliente; ahora confírmala para pasar a entrega.";
        return RedirectToPage();
    }

    /// <summary>
    /// Paso 2: El Administrador CONFIRMA la orden -> pasa a "Próximos a entrega" y notifica al cliente ("Confirmada").
    /// </summary>
    public async Task<IActionResult> OnPostConfirmarOrdenAsync(
        int pedidoId,
        bool pagoConfirmado,
        string? peticionEspecial)
    {
        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Id == pedidoId);
        if (pedido is null || (pedido.Estado != EstadoPedido.Aceptada && pedido.Estado != EstadoPedido.Pendiente))
        {
            TempData["Error"] = "La orden seleccionada no existe o ya fue confirmada.";
            return RedirectToPage();
        }

        var veniaDirectoDePendiente = pedido.Estado == EstadoPedido.Pendiente;
        if (veniaDirectoDePendiente)
        {
            pedido.FechaAceptacion ??= DateTime.Now;
            _db.NotificacionesPedido.Add(new NotificacionPedido
            {
                PedidoId = pedido.Id,
                UsuarioId = pedido.UsuarioId,
                CodigoPedido = pedido.Codigo,
                Etapa = "Aceptada",
                Titulo = "Orden aceptada por la cafetería",
                Mensaje = $"El administrador aceptó tu orden {pedido.Codigo}.",
                Leida = false,
                FechaCreacion = DateTime.Now
            });
        }

        pedido.PagoConfirmado = pagoConfirmado;
        pedido.EstadoPago = pagoConfirmado ? "pago" : "pago-contra-entrega";
        pedido.PeticionEspecial = string.IsNullOrWhiteSpace(peticionEspecial)
            ? null
            : (peticionEspecial.Trim().Length > 120 ? peticionEspecial.Trim()[..120] : peticionEspecial.Trim());
        pedido.Estado = EstadoPedido.Confirmada;
        pedido.FechaConfirmacion = DateTime.Now;

        _db.NotificacionesPedido.Add(new NotificacionPedido
        {
            PedidoId = pedido.Id,
            UsuarioId = pedido.UsuarioId,
            CodigoPedido = pedido.Codigo,
            Etapa = "Confirmada",
            Titulo = "Orden confirmada para despacho",
            Mensaje = $"Tu orden {pedido.Codigo} fue confirmada y entró a asignación de repartidor.",
            Leida = false,
            FechaCreacion = DateTime.Now
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = $"Orden {pedido.Codigo} confirmada (notificación enviada al cliente). Asigna ahora uno de los 10 deliveries.";
        return RedirectToPage();
    }

    /// <summary>
    /// Paso 3: Asigna uno de los 10 deliveries al pedido confirmado y genera el comprobante PDF.
    /// </summary>
    public async Task<IActionResult> OnPostAsignarDeliveryAsync(int pedidoId, int repartidorId)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido is null || pedido.Estado != EstadoPedido.Confirmada)
        {
            TempData["Error"] = "Solo se puede asignar delivery a una orden confirmada.";
            return RedirectToPage();
        }

        var repartidor = await _db.Repartidores.FirstOrDefaultAsync(r => r.Id == repartidorId && r.Disponible);
        if (repartidor is null)
        {
            TempData["Error"] = "Selecciona uno de los 10 deliveries disponibles.";
            return RedirectToPage();
        }

        pedido.RepartidorId = repartidor.Id;
        var rutaPdf = await _pdfService.GuardarComprobanteGeneradoAsync(pedido, repartidor);
        pedido.ComprobanteGeneradoRuta = rutaPdf;

        await _db.SaveChangesAsync();

        TempData["Success"] =
            $"Delivery {repartidor.Codigo} ({repartidor.Nombre} · Tlf {repartidor.Telefono}) asignado a {pedido.Codigo}. " +
            "Comprobante PDF generado; descárgalo y anéxalo en «Órdenes a entregar».";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetDescargarPdfAsync(int pedidoId)
    {
        var pedido = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Repartidor)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido is null || pedido.Repartidor is null)
        {
            return NotFound();
        }

        var bytes = _pdfService.GenerarPdfBytes(pedido, pedido.Repartidor);
        return File(bytes, "application/pdf", $"comprobante-{pedido.Codigo}.pdf");
    }

    /// <summary>
    /// Paso 4: Anexa el comprobante PDF, cambia el pedido a Enviado y notifica al cliente
    /// habilitando la descarga de su orden / comprobante.
    /// </summary>
    public async Task<IActionResult> OnPostAnexarYEnviarAsync(int pedidoId, IFormFile? archivoComprobante)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Repartidor)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido is null || pedido.Estado != EstadoPedido.Confirmada || pedido.RepartidorId is null)
        {
            TempData["Error"] = "La orden debe estar confirmada y tener un delivery asignado antes de enviarse.";
            return RedirectToPage();
        }

        if (archivoComprobante is null || archivoComprobante.Length == 0)
        {
            TempData["Error"] = "Debes anexar el comprobante en PDF antes de enviar el pedido.";
            return RedirectToPage();
        }

        var ext = Path.GetExtension(archivoComprobante.FileName);
        if (!string.Equals(ext, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "El archivo anexado debe ser un documento PDF (.pdf).";
            return RedirectToPage();
        }

        using var ms = new MemoryStream();
        await archivoComprobante.CopyToAsync(ms);
        var contenido = ms.ToArray();

        if (contenido.Length < 5 || Encoding.ASCII.GetString(contenido, 0, 5) != "%PDF-")
        {
            TempData["Error"] = "El archivo seleccionado no tiene un encabezado PDF válido.";
            return RedirectToPage();
        }

        var carpetaAnexos = Path.Combine(_env.WebRootPath, "comprobantes", "anexados");
        Directory.CreateDirectory(carpetaAnexos);

        var nombreAnexo = $"anexo-{pedido.Codigo}-{DateTime.Now:HHmmss}.pdf";
        var rutaFisica = Path.Combine(carpetaAnexos, nombreAnexo);
        await System.IO.File.WriteAllBytesAsync(rutaFisica, contenido);

        pedido.ComprobanteAnexadoRuta = $"/comprobantes/anexados/{nombreAnexo}";
        pedido.Estado = EstadoPedido.Enviado;
        pedido.FechaEnvio = DateTime.Now;

        var nombreDelivery = pedido.Repartidor is null
            ? "nuestro repartidor"
            : $"{pedido.Repartidor.Nombre} (Tlf: {pedido.Repartidor.Telefono})";

        _db.NotificacionesPedido.Add(new NotificacionPedido
        {
            PedidoId = pedido.Id,
            UsuarioId = pedido.UsuarioId,
            CodigoPedido = pedido.Codigo,
            Etapa = "Enviada",
            Titulo = "¡Tu pedido fue enviado!",
            Mensaje = $"Tu orden {pedido.Codigo} fue despachada con {nombreDelivery}. Ya puedes descargar tu orden / comprobante PDF.",
            Leida = false,
            FechaCreacion = DateTime.Now
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = $"¡Pedido enviado! La orden {pedido.Codigo} fue despachada, se notificó al cliente y se habilitó su comprobante PDF.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCancelarOrdenAsync(int pedidoId)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido is null || pedido.Estado == EstadoPedido.Cancelado)
        {
            return RedirectToPage();
        }

        var ids = pedido.Detalles
            .Where(d => d.ProductoId.HasValue)
            .Select(d => d.ProductoId!.Value)
            .Distinct()
            .ToList();

        var productos = await _db.Productos
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        foreach (var d in pedido.Detalles)
        {
            if (d.ProductoId.HasValue && productos.TryGetValue(d.ProductoId.Value, out var prod))
            {
                prod.Stock += d.Cantidad;
            }
        }

        pedido.Estado = EstadoPedido.Cancelado;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Orden {pedido.Codigo} cancelada y stock restaurado.";
        return RedirectToPage();
    }
}
