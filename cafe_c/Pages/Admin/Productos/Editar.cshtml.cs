using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Productos;

[Authorize]
public class EditarModel : PageModel
{
    private readonly CafeDbContext _db;

    public EditarModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Producto Producto { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var producto = await _db.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (producto is null)
        {
            return NotFound();
        }

        Producto = producto;
        await CargarCategoriasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return Page();
        }

        var productoDb = await _db.Productos.FirstOrDefaultAsync(p => p.Id == id);
        if (productoDb is null)
        {
            return NotFound();
        }

        productoDb.Nombre = Producto.Nombre.Trim();
        productoDb.Descripcion = Producto.Descripcion.Trim();
        productoDb.PrecioCop = Producto.PrecioCop;
        productoDb.Stock = Producto.Stock;
        productoDb.Disponible = Producto.Disponible;
        productoDb.Destacado = Producto.Destacado;
        productoDb.CategoriaId = Producto.CategoriaId;
        productoDb.ImagenUrl = string.IsNullOrWhiteSpace(Producto.ImagenUrl) ? null : Producto.ImagenUrl.Trim();

        await _db.SaveChangesAsync();

        TempData["Success"] = $"Producto «{productoDb.Nombre}» actualizado ({productoDb.PrecioFormateado}).";
        return RedirectToPage("Index");
    }

    private async Task CargarCategoriasAsync()
    {
        ViewData["CategoriasSelect"] = await _db.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
            .ToListAsync();
    }
}
