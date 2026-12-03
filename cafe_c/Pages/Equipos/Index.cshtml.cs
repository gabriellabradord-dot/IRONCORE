using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Equipos;

public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    [BindProperty(SupportsGet = true)]
    public EstadoEquipo? Estado { get; set; }

    public IList<Equipo> Equipos { get; private set; } = new List<Equipo>();
    public int TotalInventario { get; private set; }
    public int Operativos { get; private set; }

    public async Task OnGetAsync()
    {
        TotalInventario = await _db.Equipos.CountAsync();
        Operativos = await _db.Equipos.CountAsync(e => e.Estado == EstadoEquipo.Operativo);

        var query = _db.Equipos
            .AsNoTracking()
            .Include(e => e.Mantenimientos)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Buscar))
        {
            var terminoLower = Buscar.Trim().ToLower();
            query = query.Where(e =>
                e.Nombre.ToLower().Contains(terminoLower) ||
                e.Marca.ToLower().Contains(terminoLower));
        }

        if (Estado.HasValue)
        {
            query = query.Where(e => e.Estado == Estado.Value);
        }

        Equipos = await query
            .OrderBy(e => e.Nombre)
            .ToListAsync();
    }
}
