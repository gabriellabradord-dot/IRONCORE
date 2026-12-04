using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Productos;

[Authorize(Policy = "AdminOnly")]
public class EliminarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EliminarModel(CafeDbContext db) => _db = db;

    public Producto Producto { get; private set; } = default!;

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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var producto = await _db.Productos.FirstOrDefaultAsync(p => p.Id == id);
        if (producto is null)
        {
            return NotFound();
        }

        var nombre = producto.Nombre;
        _db.Productos.Remove(producto);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Producto «{nombre}» eliminado del catálogo.";
        return RedirectToPage("Index");
    }
}
