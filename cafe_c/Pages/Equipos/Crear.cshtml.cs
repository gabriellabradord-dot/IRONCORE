using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CafeC.Pages.Equipos;

public class CrearModel : PageModel
{
    private readonly CafeDbContext _db;

    public CrearModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Equipo Equipo { get; set; } = new();

    public void OnGet()
    {
        Equipo.FechaAdquisicion = DateTime.Today;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Normalizar();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _db.Equipos.Add(Equipo);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"El equipo «{Equipo.Nombre}» se registró correctamente.";
        return RedirectToPage("Detalles", new { id = Equipo.Id });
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
