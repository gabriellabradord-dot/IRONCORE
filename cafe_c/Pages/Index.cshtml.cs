using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;

    public IndexModel(CafeDbContext db) => _db = db;

    public int TotalProductos { get; private set; }
    public int TotalCategorias { get; private set; }
    public int TotalPedidos { get; private set; }
    public int TotalEquipos { get; private set; }
    public int Operativos { get; private set; }
    public int EnMantenimiento { get; private set; }
    public int FueraDeServicio { get; private set; }
    public int Pendientes { get; private set; }
    public int MantenimientosMes { get; private set; }
    public int TotalMantenimientos { get; private set; }
    public int TotalTecnicos { get; private set; }
    public int PorcentajeOperativo { get; private set; }
    public int PorcentajeMantenimiento { get; private set; }
    public int PorcentajeFueraServicio { get; private set; }

    public IList<Categoria> CategoriasActivas { get; private set; } = new List<Categoria>();
    public IList<Producto> ProductosDestacados { get; private set; } = new List<Producto>();
    public IList<Mantenimiento> MantenimientosRecientes { get; private set; } = new List<Mantenimiento>();

    public async Task OnGetAsync()
    {
        var hoy = DateTime.Today;

        CategoriasActivas = await _db.Categorias
            .AsNoTracking()
            .Where(c => c.Activa)
            .Include(c => c.Productos)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        TotalCategorias = CategoriasActivas.Count;
        TotalProductos = await _db.Productos.CountAsync(p => p.Disponible);
        TotalPedidos = await _db.Pedidos.CountAsync();

        ProductosDestacados = await _db.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Disponible && p.Destacado)
            .OrderBy(p => p.Nombre)
            .Take(4)
            .ToListAsync();

        if (ProductosDestacados.Count == 0)
        {
            ProductosDestacados = await _db.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Disponible)
                .OrderBy(p => p.Nombre)
                .Take(4)
                .ToListAsync();
        }

        var equipos = await _db.Equipos
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .ToListAsync();

        TotalEquipos = equipos.Count;
        Operativos = equipos.Count(e => e.Estado == EstadoEquipo.Operativo);
        EnMantenimiento = equipos.Count(e => e.Estado == EstadoEquipo.EnMantenimiento);
        FueraDeServicio = equipos.Count(e => e.Estado == EstadoEquipo.FueraDeServicio);

        PorcentajeOperativo = TotalEquipos == 0 ? 0 : (int)Math.Round(Operativos * 100.0 / TotalEquipos);
        PorcentajeMantenimiento = TotalEquipos == 0 ? 0 : (int)Math.Round(EnMantenimiento * 100.0 / TotalEquipos);
        PorcentajeFueraServicio = TotalEquipos == 0 ? 0 : (int)Math.Round(FueraDeServicio * 100.0 / TotalEquipos);

        Pendientes = await _db.Mantenimientos.CountAsync(m => m.Fecha >= hoy);
        TotalMantenimientos = await _db.Mantenimientos.CountAsync();
        TotalTecnicos = await _db.Tecnicos.CountAsync();
        MantenimientosMes = await _db.Mantenimientos.CountAsync(m =>
            m.Fecha.Month == hoy.Month && m.Fecha.Year == hoy.Year);

        MantenimientosRecientes = await _db.Mantenimientos
            .AsNoTracking()
            .Include(m => m.Equipo)
            .Include(m => m.Tecnico)
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .Take(5)
            .ToListAsync();
    }
}
