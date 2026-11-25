using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Equipos;

public class DetallesModel : PageModel
{
    private readonly CafeDbContext _db;

    public DetallesModel(CafeDbContext db) => _db = db;

    public Equipo Equipo { get; private set; } = default!;
    public IList<Mantenimiento> Historial { get; private set; } = new List<Mantenimiento>();
    public Mantenimiento? UltimoMantenimiento { get; private set; }
    public Mantenimiento? ProximoMantenimiento { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var equipo = await _db.Equipos
            .AsNoTracking()
            .Include(e => e.Mantenimientos)
                .ThenInclude(m => m.Tecnico)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipo is null)
        {
            return NotFound();
        }

        Equipo = equipo;
        Historial = equipo.Mantenimientos
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .ToList();

        UltimoMantenimiento = Historial
            .Where(m => m.Fecha <= DateTime.Today)
            .MaxBy(m => m.Fecha);

        ProximoMantenimiento = Historial
            .Where(m => m.Fecha > DateTime.Today)
            .MinBy(m => m.Fecha);

        return Page();
    }
}
