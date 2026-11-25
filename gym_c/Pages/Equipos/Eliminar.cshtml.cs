using GymC.Data;
using GymC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymC.Pages.Equipos;

public class EliminarModel : PageModel
{
    private readonly GymDbContext _db;

    public EliminarModel(GymDbContext db) => _db = db;

    [BindProperty]
    public Equipo Equipo { get; set; } = default!;

    public int TotalMantenimientos { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var equipo = await _db.Equipos
            .AsNoTracking()
            .Include(e => e.Mantenimientos)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipo is null)
        {
            return NotFound();
        }

        Equipo = equipo;
        TotalMantenimientos = equipo.Mantenimientos.Count;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var equipo = await _db.Equipos
            .Include(e => e.Mantenimientos)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipo is null)
        {
            return NotFound();
        }

        var nombre = equipo.Nombre;
        var total = equipo.Mantenimientos.Count;

        _db.Equipos.Remove(equipo);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"El equipo «{nombre}» se eliminó junto con {total} mantenimiento(s) asociado(s).";
        return RedirectToPage("Index");
    }
}
