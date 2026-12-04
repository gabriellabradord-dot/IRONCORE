using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Productos;

[Authorize(Policy = "AdminOnly")]
public class CrearModel : PageModel
{
    private readonly CafeDbContext _db;

    public CrearModel(CafeDbContext db) => _db = db;

    [BindProperty]
    public Producto Producto { get; set; } = new()
    {
        Disponible = true,
        Stock = 25,
        PrecioCop = 8500m
    };

    public async Task OnGetAsync()
    {
        await CargarCategoriasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Normalizar siempre el nombre del item a minúsculas y sin caracteres especiales.
        Producto.Nombre = TextoNormalizador.NormalizarMinusculasSinEspeciales(Producto.Nombre);
        ModelState.Remove("Producto.Nombre");
        if (!TryValidateModel(Producto, nameof(Producto)))
        {
            await CargarCategoriasAsync();
            return Page();
        }

        Producto.Descripcion = Producto.Descripcion.Trim();
        Producto.ImagenUrl = string.IsNullOrWhiteSpace(Producto.ImagenUrl) ? null : Producto.ImagenUrl.Trim();
        Producto.FechaCreacion = DateTime.Now;

        _db.Productos.Add(Producto);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Item «{Producto.Nombre}» creado con precio {Producto.PrecioFormateado}.";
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
