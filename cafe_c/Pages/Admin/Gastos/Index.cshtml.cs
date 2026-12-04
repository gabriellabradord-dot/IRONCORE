using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Gastos;

[Authorize(Policy = "AdminOnly")]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public int? Mes { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Anio { get; set; }

    [BindProperty]
    public GastoMensual NuevoGasto { get; set; } = new();

    public IList<GastoMensual> Gastos { get; private set; } = new List<GastoMensual>();
    public decimal TotalGastosCop { get; private set; }
    public decimal TotalPagadosCop { get; private set; }
    public decimal TotalPendientesCop { get; private set; }

    public async Task OnGetAsync()
    {
        await CargarAsync();
    }

    public async Task<IActionResult> OnPostCrearAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarAsync();
            return Page();
        }

        NuevoGasto.Concepto = NuevoGasto.Concepto.Trim();
        NuevoGasto.Proveedor = string.IsNullOrWhiteSpace(NuevoGasto.Proveedor) ? null : NuevoGasto.Proveedor.Trim();
        NuevoGasto.Observaciones = string.IsNullOrWhiteSpace(NuevoGasto.Observaciones) ? null : NuevoGasto.Observaciones.Trim();

        _db.GastosMensuales.Add(NuevoGasto);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Gasto «{NuevoGasto.Concepto}» por {NuevoGasto.MontoFormateado} registrado.";
        return RedirectToPage(new { Mes, Anio });
    }

    public async Task<IActionResult> OnPostAlternarPagadoAsync(int id)
    {
        var gasto = await _db.GastosMensuales.FindAsync(id);
        if (gasto is not null)
        {
            gasto.Pagado = !gasto.Pagado;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Estado de pago actualizado para «{gasto.Concepto}».";
        }
        return RedirectToPage(new { Mes, Anio });
    }

    public async Task<IActionResult> OnPostEliminarAsync(int id)
    {
        var gasto = await _db.GastosMensuales.FindAsync(id);
        if (gasto is not null)
        {
            _db.GastosMensuales.Remove(gasto);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Registro de gasto eliminado.";
        }
        return RedirectToPage(new { Mes, Anio });
    }

    private async Task CargarAsync()
    {
        var query = _db.GastosMensuales.AsNoTracking().AsQueryable();

        if (Anio.HasValue)
        {
            query = query.Where(g => g.Anio == Anio.Value);
        }
        if (Mes.HasValue)
        {
            query = query.Where(g => g.Mes == Mes.Value);
        }

        Gastos = await query
            .OrderByDescending(g => g.Anio)
            .ThenByDescending(g => g.Mes)
            .ThenByDescending(g => g.Id)
            .ToListAsync();

        TotalGastosCop = Gastos.Sum(g => g.MontoCop);
        TotalPagadosCop = Gastos.Where(g => g.Pagado).Sum(g => g.MontoCop);
        TotalPendientesCop = Gastos.Where(g => !g.Pagado).Sum(g => g.MontoCop);
    }
}
