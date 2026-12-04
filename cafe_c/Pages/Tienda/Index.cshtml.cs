using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Tienda;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly CarritoService _carrito;

    public IndexModel(CafeDbContext db, CarritoService carrito)
    {
        _db = db;
        _carrito = carrito;
    }

    [BindProperty(SupportsGet = true)]
    public int? CategoriaId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Orden { get; set; } = "destacados";

    public IList<Categoria> Categorias { get; private set; } = new List<Categoria>();
    public IList<Producto> Productos { get; private set; } = new List<Producto>();
    public int TotalDisponibles { get; private set; }

    public async Task OnGetAsync()
    {
        Categorias = await _db.Categorias
            .AsNoTracking()
            .Where(c => c.Activa)
            .Include(c => c.Productos)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        TotalDisponibles = await _db.Productos.CountAsync(p =>
            p.Disponible && (p.Categoria == null || p.Categoria.Activa));

        var query = _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Disponible && (p.Categoria == null || p.Categoria.Activa))
            .AsQueryable();

        if (CategoriaId.HasValue && CategoriaId.Value > 0)
        {
            query = query.Where(p => p.CategoriaId == CategoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(Buscar))
        {
            var terminoLower = Buscar.Trim().ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(terminoLower) ||
                p.Descripcion.ToLower().Contains(terminoLower) ||
                (p.Categoria != null && p.Categoria.Nombre.ToLower().Contains(terminoLower)));
        }

        query = Orden switch
        {
            "precio_asc" => query.OrderBy(p => p.PrecioCop).ThenBy(p => p.Nombre),
            "precio_desc" => query.OrderByDescending(p => p.PrecioCop).ThenBy(p => p.Nombre),
            "nombre" => query.OrderBy(p => p.Nombre),
            _ => query.OrderByDescending(p => p.Destacado).ThenBy(p => p.Nombre)
        };

        Productos = await query.ToListAsync();
    }

    public async Task<IActionResult> OnPostAgregarCarritoAsync(int productoId, int cantidad = 1, string? returnUrl = null)
    {
        var producto = await _db.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == productoId);

        if (producto is null)
        {
            TempData["Error"] = "El producto seleccionado no existe.";
            return RedirectToPage("/Tienda/Index");
        }

        var (agregado, mensaje) = _carrito.Agregar(producto, cantidad);
        TempData[agregado ? "Success" : "Error"] = mensaje;

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToPage(new { CategoriaId, Buscar, Orden });
    }
}
