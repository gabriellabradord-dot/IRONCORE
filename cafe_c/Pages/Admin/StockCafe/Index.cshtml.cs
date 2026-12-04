using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.StockCafe;

[Authorize(Policy = "AdminOnly")]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public StockMarcaCafe NuevaMarca { get; set; } = new()
    {
        TipoTostion = "media",
        StockKilos = 15,
        BolsasDisponibles = 30,
        CostoKiloCop = 55000
    };

    public IList<StockMarcaCafe> Marcas { get; private set; } = new List<StockMarcaCafe>();
    public decimal TotalKilos { get; private set; }
    public int TotalBolsas { get; private set; }
    public decimal ValorTotalInventarioCop { get; private set; }

    public async Task OnGetAsync()
    {
        await CargarAsync();
    }

    public async Task<IActionResult> OnPostAgregarMarcaAsync()
    {
        // Regla obligatoria: marcas y orígenes en minúsculas y sin caracteres especiales.
        NuevaMarca.Marca = TextoNormalizador.NormalizarMinusculasSinEspeciales(NuevaMarca.Marca);
        NuevaMarca.Origen = TextoNormalizador.NormalizarMinusculasSinEspeciales(NuevaMarca.Origen);
        NuevaMarca.TipoTostion = TextoNormalizador.NormalizarMinusculasSinEspeciales(NuevaMarca.TipoTostion);

        ModelState.Remove("NuevaMarca.Marca");
        ModelState.Remove("NuevaMarca.Origen");

        if (!TryValidateModel(NuevaMarca, nameof(NuevaMarca)))
        {
            await CargarAsync();
            return Page();
        }

        if (await _db.StockMarcasCafe.AnyAsync(s => s.Marca == NuevaMarca.Marca))
        {
            TempData["Error"] = $"La marca «{NuevaMarca.Marca}» ya está registrada en el stock.";
            return RedirectToPage();
        }

        NuevaMarca.Disponible = NuevaMarca.StockKilos > 0 || NuevaMarca.BolsasDisponibles > 0;
        NuevaMarca.UltimaReposicion = DateTime.Now;

        _db.StockMarcasCafe.Add(NuevaMarca);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Marca «{NuevaMarca.Marca}» agregada en minúsculas y sin caracteres especiales.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostActualizarStockAsync(int id, decimal stockKilos, int bolsasDisponibles)
    {
        var registro = await _db.StockMarcasCafe.FindAsync(id);
        if (registro is null)
        {
            return RedirectToPage();
        }

        registro.StockKilos = Math.Max(0, stockKilos);
        registro.BolsasDisponibles = Math.Max(0, bolsasDisponibles);
        registro.Disponible = registro.StockKilos > 0 || registro.BolsasDisponibles > 0;
        registro.UltimaReposicion = DateTime.Now;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Stock actualizado para «{registro.Marca}».";
        return RedirectToPage();
    }

    private async Task CargarAsync()
    {
        Marcas = await _db.StockMarcasCafe
            .AsNoTracking()
            .OrderBy(s => s.Marca)
            .ToListAsync();

        TotalKilos = Marcas.Sum(m => m.StockKilos);
        TotalBolsas = Marcas.Sum(m => m.BolsasDisponibles);
        ValorTotalInventarioCop = Marcas.Sum(m => m.ValorInventarioCop);
    }
}
