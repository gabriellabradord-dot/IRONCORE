using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Mantenimientos;

public class EliminarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EliminarModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Mantenimiento Mantenimiento { get; set; } = default!;

    public string? NombreEquipo { get; private set; }
    public string? NombreTecnico { get; private set; }
    public int OtrosMantenimientos { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var mantenimiento = await _db.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipo)
            .Include(m => m.Tecnico)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mantenimiento is null)
        {
            return NotFound();
        }

        Mantenimiento = mantenimiento;
        NombreEquipo = mantenimiento.Equipo?.Nombre;
        NombreTecnico = mantenimiento.Tecnico?.Nombre;
        OtrosMantenimientos = await _db.Mantenimientos.CountAsync(m =>
            m.EquipoId == mantenimiento.EquipoId && m.Id != mantenimiento.Id);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var mantenimiento = await _db.Mantenimientos
            .Include(m => m.Equipo)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mantenimiento is null)
        {
            return NotFound();
        }

        var equipoId = mantenimiento.EquipoId;
        var nombreEquipo = mantenimiento.Equipo?.Nombre ?? $"EQ-{equipoId:D3}";

        _db.Mantenimientos.Remove(mantenimiento);
        await _db.SaveChangesAsync();

        // Si el equipo se queda sin mantenimientos, vuelve a estar operativo.
        var equipo = await _db.Equipos.FindAsync(equipoId);
        if (equipo is not null && equipo.Estado != EstadoEquipo.FueraDeServicio)
        {
            var tieneMantenimientos = await _db.Mantenimientos.AnyAsync(m => m.EquipoId == equipoId);
            equipo.Estado = tieneMantenimientos ? EstadoEquipo.EnMantenimiento : EstadoEquipo.Operativo;
            await _db.SaveChangesAsync();
        }

        TempData["Success"] = $"El mantenimiento se eliminó correctamente. Estado de «{nombreEquipo}» actualizado.";
        return RedirectToPage("Index");
    }
}
