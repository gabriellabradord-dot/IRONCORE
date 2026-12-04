using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Panaderia;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly CarritoService _orden;

    public IndexModel(CafeDbContext db, CarritoService orden)
    {
        _db = db;
        _orden = orden;
    }

    [BindProperty(SupportsGet = true)]
    public int? CategoriaId { get; set; }

    public IList<Producto> Productos { get; private set; } = new List<Producto>();
    public IList<Producto> Especiales { get; private set; } = new List<Producto>();
    public IList<Categoria> Categorias { get; private set; } = new List<Categoria>();

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.IsInRole(nameof(RolUsuario.Administrador)))
        {
            return RedirectToPage("/Admin/Index");
        }

        var todos = await _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Disponible && p.Seccion == "panaderia" && (p.Categoria == null || p.Categoria.Activa))
            .OrderByDescending(p => p.Destacado)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

        Especiales = todos
            .Where(p => p.EsComboEspecial)
            .Concat(todos.Where(p => !p.EsComboEspecial))
            .Take(5)
            .ToList();

        Categorias = await _db.Categorias
            .AsNoTracking()
            .Where(c => c.Activa && c.Seccion == "panaderia")
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        Productos = CategoriaId.HasValue && CategoriaId.Value > 0
            ? todos.Where(p => p.CategoriaId == CategoriaId.Value).ToList()
            : todos;

        return Page();
    }

    public async Task<IActionResult> OnPostAgregarAsync(
        int productoId,
        int cantidad = 1,
        string? temperatura = null,
        string? sabor = null,
        string? comentario = null,
        bool comprarAhora = false)
    {
        var producto = await _db.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == productoId && p.Seccion == "panaderia");

        if (producto is null)
        {
            TempData["Error"] = "El producto de panadería ya no está disponible.";
            return RedirectToPage();
        }

        var configuracion = OpcionesSeccion.ConfiguracionPan(producto, temperatura, sabor);
        var (agregado, mensaje) = _orden.AgregarPersonalizado(
            producto,
            Math.Max(1, cantidad),
            0m,
            string.IsNullOrWhiteSpace(configuracion) ? null : configuracion,
            comentario);

        TempData[agregado ? "Success" : "Error"] = mensaje;

        return comprarAhora && agregado
            ? RedirectToPage("/Orden/Index")
            : RedirectToPage();
    }
}
