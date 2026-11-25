using GymC.Data;
using GymC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymC.Pages.Tecnicos;

public class IndexModel : PageModel
{
    private readonly GymDbContext _db;

    public IndexModel(GymDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    public IList<Tecnico> Tecnicos { get; private set; } = new List<Tecnico>();
    public int TotalTecnicos { get; private set; }
    public int TotalEspecialidades { get; private set; }

    public async Task OnGetAsync()
    {
        TotalTecnicos = await _db.Tecnicos.CountAsync();
        TotalEspecialidades = await _db.Tecnicos
            .Select(t => t.Especialidad)
            .Distinct()
            .CountAsync();

        var query = _db.Tecnicos
            .AsNoTracking()
            .Include(t => t.Mantenimientos)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Buscar))
        {
            var termino = Buscar.Trim();
            query = query.Where(t => t.Nombre.Contains(termino) || t.Especialidad.Contains(termino));
        }

        Tecnicos = await query.OrderBy(t => t.Nombre).ToListAsync();
    }
}
