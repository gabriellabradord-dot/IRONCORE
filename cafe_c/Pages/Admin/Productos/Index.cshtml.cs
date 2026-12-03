using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Admin.Productos;

[Authorize]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? Buscar { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoriaId { get; set; }

    [BindProperty]
    public string? NuevaCategoriaNombre { get; set; }

    [BindProperty]
    public string? NuevaCategoriaDescripcion { get; set; }

    public IList<Producto> Productos { get; private set; } = new List<Producto>();
    public IList<Categoria> Categorias { get; private set; } = new List<Categoria>();
    public int TotalProductos { get; private set; }
    public int Disponibles { get; private set; }
    public int SinStock { get; private set; }
    public int TotalCategorias { get; private set; }

    public async Task OnGetAsync()
    {
        await CargarDatosAsync();
    }

    public async Task<IActionResult> OnPostCrearCategoriaAsync()
    {
        var nombre = (NuevaCategoriaNombre ?? string.Empty).Trim();
        if (nombre.Length < 3 || nombre.Length > 60)
        {
            TempData["Error"] = "El nombre de la categoría debe tener entre 3 y 60 caracteres.";
            return RedirectToPage(new { Buscar, CategoriaId });
        }

        var slug = Categoria.GenerarSlug(nombre);
        var existe = await _db.Categorias.AnyAsync(c =>
            c.Nombre.ToLower() == nombre.ToLower() || c.Slug == slug);

        if (existe)
        {
            TempData["Error"] = $"Ya existe una categoría llamada «{nombre}».";
            return RedirectToPage(new { Buscar, CategoriaId });
        }

        _db.Categorias.Add(new Categoria
        {
            Nombre = nombre,
            Slug = slug,
            Descripcion = string.IsNullOrWhiteSpace(NuevaCategoriaDescripcion)
                ? null
                : NuevaCategoriaDescripcion.Trim(),
            Icono = "fa-solid fa-mug-hot",
            Activa = true
        });

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Categoría «{nombre}» creada correctamente.";
        return RedirectToPage();
    }

    private async Task CargarDatosAsync()
    {
        Categorias = await _db.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        TotalCategorias = Categorias.Count;
        TotalProductos = await _db.Productos.CountAsync();
        Disponibles = await _db.Productos.CountAsync(p => p.Disponible && p.Stock > 0);
        SinStock = await _db.Productos.CountAsync(p => p.Stock == 0 || !p.Disponible);

        var query = _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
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
                p.Descripcion.ToLower().Contains(terminoLower));
        }

        Productos = await query
            .OrderBy(p => p.Categoria != null ? p.Categoria.Nombre : "")
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }
}
