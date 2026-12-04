using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    public IList<Producto> DestacadosPanaderia { get; private set; } = new List<Producto>();
    public IList<Producto> DestacadosBebidas { get; private set; } = new List<Producto>();
    public IList<Producto> DestacadosGrano { get; private set; } = new List<Producto>();

    public async Task<IActionResult> OnGetAsync()
    {
        // Si entra un Administrador, va directamente a su Dashboard exclusivo sin ver tienda.
        if (User.IsInRole(nameof(RolUsuario.Administrador)))
        {
            return RedirectToPage("/Admin/Index");
        }

        var activos = await _db.Productos
            .AsNoTracking()
            .Where(p => p.Disponible && p.Stock > 0)
            .OrderByDescending(p => p.Destacado)
            .ThenBy(p => p.Id)
            .ToListAsync();

        DestacadosPanaderia = activos.Where(p => p.Seccion == "panaderia").Take(3).ToList();
        DestacadosBebidas = activos.Where(p => p.Seccion == "bebidas").Take(3).ToList();
        DestacadosGrano = activos.Where(p => p.Seccion == "cafe-grano").Take(3).ToList();

        return Page();
    }
}
