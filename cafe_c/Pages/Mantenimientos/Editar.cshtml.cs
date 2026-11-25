using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Mantenimientos;

public class EditarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EditarModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Mantenimiento Mantenimiento { get; set; } = new();

    public IList<Equipo> Equipos { get; private set; } = new List<Equipo>();
    public IList<Tecnico> Tecnicos { get; private set; } = new List<Tecnico>();
    public string? NombreEquipoOriginal { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var mantenimiento = await _db.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipo)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mantenimiento is null)
        {
            return NotFound();
        }

        Mantenimiento = mantenimiento;
        NombreEquipoOriginal = mantenimiento.Equipo?.Nombre;
        await CargarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id != Mantenimiento.Id)
        {
            return NotFound();
        }

        Normalizar();

        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return Page();
        }

        var mantenimiento = await _db.Mantenimientos.FirstOrDefaultAsync(m => m.Id == id);
        if (mantenimiento is null)
        {
            return NotFound();
        }

        var equipo = await _db.Equipos.FindAsync(Mantenimiento.EquipoId);
        if (equipo is null)
        {
            ModelState.AddModelError("Mantenimiento.EquipoId", "El equipo seleccionado no existe.");
            await CargarListasAsync();
            return Page();
        }

        if (!await _db.Tecnicos.AnyAsync(t => t.Id == Mantenimiento.TecnicoId))
        {
            ModelState.AddModelError("Mantenimiento.TecnicoId", "El técnico seleccionado no existe.");
            await CargarListasAsync();
            return Page();
        }

        var existe = await _db.Mantenimientos.AnyAsync(m =>
            m.Id != id &&
            m.EquipoId == Mantenimiento.EquipoId &&
            m.Fecha.Date == Mantenimiento.Fecha.Date);

        if (existe)
        {
            ModelState.AddModelError("Mantenimiento.Fecha",
                "Este equipo ya tiene otro mantenimiento registrado en esa fecha. Elige un día diferente.");
            await CargarListasAsync();
            return Page();
        }

        var equipoOriginalId = mantenimiento.EquipoId;

        mantenimiento.EquipoId = Mantenimiento.EquipoId;
        mantenimiento.Fecha = Mantenimiento.Fecha.Date;
        mantenimiento.Tipo = Mantenimiento.Tipo;
        mantenimiento.Descripcion = Mantenimiento.Descripcion;
        mantenimiento.TecnicoId = Mantenimiento.TecnicoId;

        equipo.Estado = EstadoEquipo.EnMantenimiento;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Mantenimiento.Fecha",
                "No fue posible guardar: ya existe un mantenimiento para este equipo en esa fecha.");
            await CargarListasAsync();
            return Page();
        }

        if (equipoOriginalId != mantenimiento.EquipoId)
        {
            await ActualizarEstadoEquipoAsync(equipoOriginalId);
            await _db.SaveChangesAsync();
        }

        TempData["Success"] = "El mantenimiento se actualizó correctamente.";
        return RedirectToPage("Detalles", new { id });
    }

    private async Task CargarListasAsync()
    {
        Equipos = await _db.Equipos.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();
        Tecnicos = await _db.Tecnicos.AsNoTracking().OrderBy(t => t.Nombre).ToListAsync();

        if (Mantenimiento.EquipoId > 0)
        {
            NombreEquipoOriginal = Equipos.FirstOrDefault(e => e.Id == Mantenimiento.EquipoId)?.Nombre;
        }
    }

    private async Task ActualizarEstadoEquipoAsync(int equipoId)
    {
        var equipo = await _db.Equipos.FindAsync(equipoId);
        if (equipo is null || equipo.Estado == EstadoEquipo.FueraDeServicio)
        {
            return;
        }

        var tieneMantenimientos = await _db.Mantenimientos.AnyAsync(m => m.EquipoId == equipoId);
        equipo.Estado = tieneMantenimientos ? EstadoEquipo.EnMantenimiento : EstadoEquipo.Operativo;
    }

    private void Normalizar()
    {
        Mantenimiento.Descripcion = (Mantenimiento.Descripcion ?? string.Empty).Trim();
        Mantenimiento.Fecha = Mantenimiento.Fecha.Date;
    }
}
