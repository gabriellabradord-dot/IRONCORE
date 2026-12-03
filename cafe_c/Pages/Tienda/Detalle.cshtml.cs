using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Tienda;

[AllowAnonymous]
public class DetalleModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly CarritoService _carrito;

    public DetalleModel(CafeDbContext db, CarritoService carrito)
    {
        _db = db;
        _carrito = carrito;
    }

    public Producto Producto { get; private set; } = default!;
    public IList<Producto> Relacionados { get; private set; } = new List<Producto>();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var producto = await _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        Producto = producto;

        Relacionados = await _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Disponible && p.CategoriaId == producto.CategoriaId && p.Id != producto.Id)
            .OrderBy(p => p.Nombre)
            .Take(3)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int cantidad = 1)
    {
        var producto = await _db.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        var (agregado, mensaje) = _carrito.Agregar(producto, cantidad);
        TempData[agregado ? "Success" : "Error"] = mensaje;

        return RedirectToPage(new { id });
    }
}
