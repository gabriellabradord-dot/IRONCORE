using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Tecnicos;

public class EditarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EditarModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Tecnico Tecnico { get; set; } = new();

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
        if (id != Tecnico.Id)
        {
            return NotFound();
        }

        Tecnico.Nombre = (Tecnico.Nombre ?? string.Empty).Trim();
        Tecnico.Especialidad = (Tecnico.Especialidad ?? string.Empty).Trim();

        if (!ModelState.IsValid)
        {
            ServiciosAsignados = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == id);
            return Page();
        }

        var existe = await _db.Tecnicos.AnyAsync(t =>
            t.Id != id && t.Nombre.ToLower() == Tecnico.Nombre.ToLower());

        if (existe)
        {
            ModelState.AddModelError("Tecnico.Nombre", "Ya existe otro técnico registrado con ese nombre.");
            ServiciosAsignados = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == id);
            return Page();
        }

        var tecnico = await _db.Tecnicos.FindAsync(id);
        if (tecnico is null)
        {
            return NotFound();
        }

        tecnico.Nombre = Tecnico.Nombre;
        tecnico.Especialidad = Tecnico.Especialidad;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Tecnico.Nombre", "Ya existe otro técnico registrado con ese nombre.");
            ServiciosAsignados = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == id);
            return Page();
        }

        TempData["Success"] = $"El técnico «{tecnico.Nombre}» se actualizó correctamente.";
        return RedirectToPage("Index");
    }
}
