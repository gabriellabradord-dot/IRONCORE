using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.ProcesoPedido;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly CarritoService _orden;
    private readonly ComprobantePdfService _pdfService;
    private readonly IWebHostEnvironment _env;

    public IndexModel(
        CafeDbContext db,
        CarritoService orden,
        ComprobantePdfService pdfService,
        IWebHostEnvironment env)
    {
        _db = db;
        _orden = orden;
        _pdfService = pdfService;
        _env = env;
    }

    [BindProperty(SupportsGet = true)]
    public string? Codigo { get; set; }

    public IList<Pedido> MisPedidos { get; private set; } = new List<Pedido>();
    public IList<NotificacionPedido> Notificaciones { get; private set; } = new List<NotificacionPedido>();
    public int SinLeerCount { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.IsInRole(nameof(RolUsuario.Administrador)))
        {
            return RedirectToPage("/Admin/Index");
        }

        if (!string.IsNullOrWhiteSpace(Codigo))
        {
            var existe = await _db.Pedidos.AnyAsync(p => p.Codigo.ToUpper() == Codigo.Trim().ToUpperInvariant());
            if (existe)
            {
                _orden.RegistrarPedidoDelCliente(Codigo.Trim().ToUpperInvariant());
            }
        }

        await CargarDatosClienteAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostMarcarLeidasAsync()
    {
        var idsPedidos = await ObtenerIdsPedidosDelClienteAsync();
        if (idsPedidos.Count > 0)
        {
            var pendientesLectura = await _db.NotificacionesPedido
                .Where(n => idsPedidos.Contains(n.PedidoId) && !n.Leida)
                .ToListAsync();

            foreach (var n in pendientesLectura)
            {
                n.Leida = true;
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Notificaciones marcadas como leídas.";
        }

        return RedirectToPage(new { Codigo });
    }

    /// <summary>
    /// Descarga la orden / comprobante PDF para el cliente únicamente cuando el pedido ya fue enviado.
    /// </summary>
    public async Task<IActionResult> OnGetDescargarComprobanteAsync(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return NotFound();
        }

        var codigoNorm = codigo.Trim().ToUpperInvariant();
        var pedido = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Repartidor)
            .FirstOrDefaultAsync(p => p.Codigo.ToUpper() == codigoNorm);

        if (pedido is null)
        {
            return NotFound();
        }

        // Solo disponible cuando el administrador ya envió la orden
        if (pedido.Estado != EstadoPedido.Enviado && pedido.Estado != EstadoPedido.Entregado)
        {
            TempData["Error"] = "El comprobante estará disponible para descargar apenas el administrador envíe tu pedido.";
            return RedirectToPage(new { Codigo = pedido.Codigo });
        }

        // 1. Servir el comprobante PDF anexado por el administrador si está disponible en disco
        if (!string.IsNullOrWhiteSpace(pedido.ComprobanteAnexadoRuta))
        {
            var relativo = pedido.ComprobanteAnexadoRuta.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var rutaFisica = Path.Combine(_env.WebRootPath, relativo);
            if (System.IO.File.Exists(rutaFisica))
            {
                var bytesAnexo = await System.IO.File.ReadAllBytesAsync(rutaFisica);
                return File(bytesAnexo, "application/pdf", $"orden-comprobante-{pedido.Codigo}.pdf");
            }
        }

        // 2. Respaldo: si hay repartidor, generar comprobante oficial al vuelo
        var repartidor = pedido.Repartidor ?? new Repartidor
        {
            Codigo = "DEL-01",
            Nombre = "Flota CaféCore",
            Telefono = "3004128891",
            Vehiculo = "Domicilio CaféCore"
        };

        var bytesPdf = _pdfService.GenerarPdfBytes(pedido, repartidor);
        return File(bytesPdf, "application/pdf", $"orden-comprobante-{pedido.Codigo}.pdf");
    }

    private async Task<List<int>> ObtenerIdsPedidosDelClienteAsync()
    {
        int? usuarioId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)
            ? uid
            : null;

        var codigosSesion = _orden.ObtenerCodigosPedidosSesion();

        return await _db.Pedidos
            .AsNoTracking()
            .Where(p =>
                (usuarioId.HasValue && p.UsuarioId == usuarioId.Value) ||
                codigosSesion.Contains(p.Codigo.ToUpper()))
            .Select(p => p.Id)
            .ToListAsync();
    }

    private async Task CargarDatosClienteAsync()
    {
        int? usuarioId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)
            ? uid
            : null;

        var codigosSesion = _orden.ObtenerCodigosPedidosSesion();

        MisPedidos = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Repartidor)
            .Where(p =>
                (usuarioId.HasValue && p.UsuarioId == usuarioId.Value) ||
                codigosSesion.Contains(p.Codigo.ToUpper()))
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync();

        var ids = MisPedidos.Select(p => p.Id).ToList();
        if (ids.Count > 0)
        {
            Notificaciones = await _db.NotificacionesPedido
                .AsNoTracking()
                .Where(n => ids.Contains(n.PedidoId))
                .OrderByDescending(n => n.FechaCreacion)
                .ThenByDescending(n => n.Id)
                .ToListAsync();

            SinLeerCount = Notificaciones.Count(n => !n.Leida);
        }
    }
}
