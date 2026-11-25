using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Mantenimientos;

public class DetallesModel : PageModel
{
    private readonly CafeDbContext _db;

    public DetallesModel(CafeDbContext db) => _db = db;

    public Mantenimiento Mantenimiento { get; private set; } = default!;
    public int ServiciosTecnico { get; private set; }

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
        ServiciosTecnico = await _db.Mantenimientos.CountAsync(m => m.TecnicoId == mantenimiento.TecnicoId);
        return Page();
    }
}
