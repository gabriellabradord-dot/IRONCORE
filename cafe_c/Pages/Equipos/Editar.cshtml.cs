using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Equipos;

public class EditarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EditarModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Equipo Equipo { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var equipo = await _db.Equipos.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (equipo is null)
        {
            return NotFound();
        }

        Equipo = equipo;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id != Equipo.Id)
        {
            return NotFound();
        }

        Normalizar();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var equipo = await _db.Equipos.FindAsync(id);
        if (equipo is null)
        {
            return NotFound();
        }

        equipo.Nombre = Equipo.Nombre;
        equipo.Marca = Equipo.Marca;
        equipo.Estado = Equipo.Estado;
        equipo.FechaAdquisicion = Equipo.FechaAdquisicion.Date;
        equipo.ImagenUrl = Equipo.ImagenUrl;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"El equipo «{equipo.Nombre}» se actualizó correctamente.";
        return RedirectToPage("Detalles", new { id });
    }

    private void Normalizar()
    {
        Equipo.Nombre = (Equipo.Nombre ?? string.Empty).Trim();
        Equipo.Marca = (Equipo.Marca ?? string.Empty).Trim();
        Equipo.ImagenUrl = string.IsNullOrWhiteSpace(Equipo.ImagenUrl)
            ? null
            : Equipo.ImagenUrl.Trim();
    }
}
