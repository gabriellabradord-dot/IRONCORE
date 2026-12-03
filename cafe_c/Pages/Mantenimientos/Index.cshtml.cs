using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Mantenimientos;

public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    [BindProperty(SupportsGet = true)]
    public TipoMantenimiento? Tipo { get; set; }

    public IList<Mantenimiento> Mantenimientos { get; private set; } = new List<Mantenimiento>();
    public int TotalRegistros { get; private set; }
    public int Programados { get; private set; }

    public async Task OnGetAsync()
    {
        TotalRegistros = await _db.Mantenimientos.CountAsync();
        Programados = await _db.Mantenimientos.CountAsync(m => m.Fecha >= DateTime.Today);

        var query = _db.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipo)
            .Include(m => m.Tecnico)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Buscar))
        {
            var terminoLower = Buscar.Trim().ToLower();
            query = query.Where(m =>
                (m.Equipo != null && m.Equipo.Nombre.ToLower().Contains(terminoLower)) ||
                (m.Tecnico != null && m.Tecnico.Nombre.ToLower().Contains(terminoLower)) ||
                m.Descripcion.ToLower().Contains(terminoLower));
        }

        if (Tipo.HasValue)
        {
            query = query.Where(m => m.Tipo == Tipo.Value);
        }

        Mantenimientos = await query
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .ToListAsync();
    }
}
