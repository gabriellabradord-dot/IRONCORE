using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Bebidas;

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

    public IList<Producto> Productos { get; private set; } = new List<Producto>();
    public IList<Producto> Especiales { get; private set; } = new List<Producto>();
    public IReadOnlyList<OpcionProducto> Tamanos { get; } = OpcionesSeccion.TamanosBebida;
    public IReadOnlyList<OpcionProducto> TiposLeche { get; } = OpcionesSeccion.TiposLeche;

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.IsInRole(nameof(RolUsuario.Administrador)))
        {
            return RedirectToPage("/Admin/Index");
        }

        var todos = await _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Disponible && p.Seccion == "bebidas" && (p.Categoria == null || p.Categoria.Activa))
            .OrderByDescending(p => p.Destacado)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

        Productos = todos;

        Especiales = todos
            .Where(p => p.EsComboEspecial)
            .Concat(todos.Where(p => !p.EsComboEspecial))
            .Take(5)
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAgregarAsync(
        int productoId,
        int cantidad = 1,
        string? tamano = null,
        string? leche = null,
        bool azucar = false,
        bool vainilla = false,
        string? comentario = null,
        bool comprarAhora = false)
    {
        var producto = await _db.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == productoId && p.Seccion == "bebidas");

        if (producto is null)
        {
            TempData["Error"] = "La bebida seleccionada ya no está disponible.";
            return RedirectToPage();
        }

        var recargo = OpcionesSeccion.RecargoBebida(tamano, azucar, vainilla, leche);
        var configuracion = OpcionesSeccion.ConfiguracionBebida(tamano, azucar, vainilla, leche);

        var (agregado, mensaje) = _orden.AgregarPersonalizado(
            producto,
            Math.Max(1, cantidad),
            recargo,
            configuracion,
            comentario);

        TempData[agregado ? "Success" : "Error"] = mensaje;

        return comprarAhora && agregado
            ? RedirectToPage("/Orden/Index")
            : RedirectToPage();
    }
}
