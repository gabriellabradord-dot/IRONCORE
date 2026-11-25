using GymC.Data;
using GymC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymC.Pages.Mantenimientos;

public class IndexModel : PageModel
{
    private readonly GymDbContext _db;

    public IndexModel(GymDbContext db) => _db = db;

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
            var termino = Buscar.Trim();
            query = query.Where(m =>
                (m.Equipo != null && m.Equipo.Nombre.Contains(termino)) ||
                (m.Tecnico != null && m.Tecnico.Nombre.Contains(termino)) ||
                m.Descripcion.Contains(termino));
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
