using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Carrito;

[AllowAnonymous]
public class ConfirmacionModel : PageModel
{
    private readonly CafeDbContext _db;

    public ConfirmacionModel(CafeDbContext db) => _db = db;

    public Pedido Pedido { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(string codigo)
    {
        var pedido = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Codigo == codigo);

        if (pedido is null)
        {
            return NotFound();
        }

        Pedido = pedido;
        return Page();
    }
}
