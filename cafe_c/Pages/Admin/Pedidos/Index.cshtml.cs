using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Pedidos;

[Authorize]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public EstadoPedido? Estado { get; set; }

    public IList<Pedido> Pedidos { get; private set; } = new List<Pedido>();
    public int TotalPedidos { get; private set; }
    public int Pendientes { get; private set; }
    public decimal VentasTotalesCop { get; private set; }

    public async Task OnGetAsync()
    {
        TotalPedidos = await _db.Pedidos.CountAsync();
        Pendientes = await _db.Pedidos.CountAsync(p =>
            p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.EnPreparacion);
        VentasTotalesCop = await _db.Pedidos
            .Where(p => p.Estado != EstadoPedido.Cancelado)
            .SumAsync(p => (decimal?)p.TotalCop) ?? 0m;

        var query = _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .AsQueryable();

        if (Estado.HasValue)
        {
            query = query.Where(p => p.Estado == Estado.Value);
        }

        Pedidos = await query
            .OrderByDescending(p => p.FechaCreacion)
            .ThenByDescending(p => p.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCambiarEstadoAsync(int pedidoId, EstadoPedido nuevoEstado)
    {
        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Id == pedidoId);
        if (pedido is null)
        {
            TempData["Error"] = "No encontramos el pedido solicitado.";
            return RedirectToPage(new { Estado });
        }

        pedido.Estado = nuevoEstado;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Estado del pedido {pedido.Codigo} actualizado a «{nuevoEstado.ToDisplayName()}».";
        return RedirectToPage(new { Estado });
    }
}
