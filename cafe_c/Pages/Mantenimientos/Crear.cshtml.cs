using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Mantenimientos;

public class CrearModel : PageModel
{
    private readonly CafeDbContext _db;

    public CrearModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Mantenimiento Mantenimiento { get; set; } = new();

    public IList<Equipo> Equipos { get; private set; } = new List<Equipo>();
    public IList<Tecnico> Tecnicos { get; private set; } = new List<Tecnico>();
    public Equipo? EquipoSeleccionado { get; private set; }

    public async Task OnGetAsync(int? equipoId)
    {
        await CargarListasAsync();

        Mantenimiento.Fecha = DateTime.Today;

        if (equipoId.HasValue && Equipos.Any(e => e.Id == equipoId.Value))
        {
            Mantenimiento.EquipoId = equipoId.Value;
            EquipoSeleccionado = Equipos.First(e => e.Id == equipoId.Value);
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Normalizar();

        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return Page();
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
            m.EquipoId == Mantenimiento.EquipoId &&
            m.Fecha.Date == Mantenimiento.Fecha.Date);

        if (existe)
        {
            ModelState.AddModelError("Mantenimiento.Fecha",
                "Este equipo ya tiene un mantenimiento registrado en esa fecha. Elige otro día.");
            await CargarListasAsync();
            return Page();
        }

        _db.Mantenimientos.Add(Mantenimiento);

        // Regla de negocio: al registrar un mantenimiento el equipo pasa a "En Mantenimiento".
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

        TempData["Success"] =
            $"Mantenimiento registrado. «{equipo.Nombre}» ahora está en estado En Mantenimiento.";
        return RedirectToPage("Index");
    }

    private async Task CargarListasAsync()
    {
        Equipos = await _db.Equipos.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();
        Tecnicos = await _db.Tecnicos.AsNoTracking().OrderBy(t => t.Nombre).ToListAsync();

        EquipoSeleccionado = Mantenimiento.EquipoId > 0
            ? Equipos.FirstOrDefault(e => e.Id == Mantenimiento.EquipoId)
            : null;
    }

    private void Normalizar()
    {
        Mantenimiento.Descripcion = (Mantenimiento.Descripcion ?? string.Empty).Trim();
        Mantenimiento.Fecha = Mantenimiento.Fecha.Date;
    }
}
