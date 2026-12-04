using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Pedidos;

[AllowAnonymous]
public class SeguimientoModel : PageModel
{
    private readonly CafeDbContext _db;

    public SeguimientoModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? Codigo { get; set; }

    public Pedido? PedidoConsultado { get; private set; }
    public bool BusquedaRealizada { get; private set; }
    public IList<Pedido> MisPedidos { get; private set; } = new List<Pedido>();

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrWhiteSpace(Codigo))
        {
            BusquedaRealizada = true;
            var codigoLimpio = Codigo.Trim().ToUpperInvariant();
            PedidoConsultado = await _db.Pedidos
                .AsNoTracking()
                .Include(p => p.Detalles)
                .Include(p => p.Repartidor)
                .FirstOrDefaultAsync(p => p.Codigo.ToUpper() == codigoLimpio);
        }

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
        {
            MisPedidos = await _db.Pedidos
                .AsNoTracking()
                .Include(p => p.Detalles)
                .Include(p => p.Repartidor)
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaCreacion)
                .ThenByDescending(p => p.Id)
                .ToListAsync();
        }
    }
}
