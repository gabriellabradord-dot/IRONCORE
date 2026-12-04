using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin;

[Authorize(Policy = "AdminOnly")]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    public int OrdenesPendientesCount { get; private set; }
    public int ProximosAEntregaCount { get; private set; }
    public int OrdenesAEntregarCount { get; private set; }
    public int OrdenesEnviadasCount { get; private set; }
    public int DeliveriesDisponibles { get; private set; }
    public int TotalMarcasCafe { get; private set; }
    public decimal KilosTotalesCafe { get; private set; }
    public decimal VentasAcumuladasCop { get; private set; }
    public decimal GastosMesActualCop { get; private set; }
    public int TotalItemsCarta { get; private set; }

    public IList<Pedido> UltimasOrdenes { get; private set; } = new List<Pedido>();
    public IList<StockMarcaCafe> MarcasBajas { get; private set; } = new List<StockMarcaCafe>();

    public async Task OnGetAsync()
    {
        var pedidos = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Repartidor)
            .OrderByDescending(p => p.NumeroLlegada)
            .ToListAsync();

        OrdenesPendientesCount = pedidos.Count(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.Aceptada);
        ProximosAEntregaCount = pedidos.Count(p => p.Estado == EstadoPedido.Confirmada && p.RepartidorId is null);
        OrdenesAEntregarCount = pedidos.Count(p => p.Estado == EstadoPedido.Confirmada && p.RepartidorId is not null);
        OrdenesEnviadasCount = pedidos.Count(p => p.Estado == EstadoPedido.Enviado || p.Estado == EstadoPedido.Entregado);
        VentasAcumuladasCop = pedidos.Where(p => p.Estado != EstadoPedido.Cancelado).Sum(p => p.TotalCop);

        UltimasOrdenes = pedidos.Take(8).ToList();

        DeliveriesDisponibles = await _db.Repartidores.CountAsync(r => r.Disponible);

        var marcas = await _db.StockMarcasCafe.AsNoTracking().OrderBy(s => s.StockKilos).ToListAsync();
        TotalMarcasCafe = marcas.Count;
        KilosTotalesCafe = marcas.Sum(m => m.StockKilos);
        MarcasBajas = marcas.Take(5).ToList();

        var gastos = await _db.GastosMensuales.AsNoTracking().ToListAsync();
        GastosMesActualCop = gastos.Sum(g => g.MontoCop);

        TotalItemsCarta = await _db.Productos.CountAsync();
    }
}
