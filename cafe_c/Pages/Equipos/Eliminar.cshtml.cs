using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Equipos;

public class EliminarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EliminarModel(CafeDbContext db) => _db = db;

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
