using GymC.Data;
using GymC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymC.Pages.Tecnicos;

public class EliminarModel : PageModel
{
    private readonly GymDbContext _db;

    public EliminarModel(GymDbContext db) => _db = db;

    [BindProperty]
    public Tecnico Tecnico { get; set; } = default!;

    public int ServiciosAsignados { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var tecnico = await _db.Tecnicos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        if (tecnico is null)
        {
            return NotFound();
        }

        Tecnico = tecnico;
        ServiciosAsignados = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var tecnico = await _db.Tecnicos.FindAsync(id);
        if (tecnico is null)
        {
            return NotFound();
        }

        var servicios = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == id);
        if (servicios > 0)
        {
            TempData["Error"] =
                $"No se puede eliminar a «{tecnico.Nombre}» porque tiene {servicios} mantenimiento(s) asignado(s). Reasigna esos servicios primero.";
            return RedirectToPage("Index");
        }

        var nombre = tecnico.Nombre;
        _db.Tecnicos.Remove(tecnico);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"El técnico «{nombre}» se eliminó correctamente.";
        return RedirectToPage("Index");
    }
}
