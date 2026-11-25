using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Tecnicos;

public class CrearModel : PageModel
{
    private readonly CafeDbContext _db;

    public CrearModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Tecnico Tecnico { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        Tecnico.Nombre = (Tecnico.Nombre ?? string.Empty).Trim();
        Tecnico.Especialidad = (Tecnico.Especialidad ?? string.Empty).Trim();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existe = await _db.Tecnicos.AnyAsync(t => t.Nombre.ToLower() == Tecnico.Nombre.ToLower());
        if (existe)
        {
            ModelState.AddModelError("Tecnico.Nombre", "Ya existe un técnico registrado con ese nombre.");
            return Page();
        }

        _db.Tecnicos.Add(Tecnico);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Tecnico.Nombre", "Ya existe un técnico registrado con ese nombre.");
            return Page();
        }

        TempData["Success"] = $"El técnico «{Tecnico.Nombre}» se registró correctamente.";
        return RedirectToPage("Index");
    }
}
