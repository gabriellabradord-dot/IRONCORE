using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Orden;

[AllowAnonymous]
public class ConfirmacionModel : PageModel
{
    private readonly CafeDbContext _db;

    public ConfirmacionModel(CafeDbContext db) => _db = db;

    public Pedido Pedido { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(string? codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return RedirectToPage("/Index");
        }

        var pedido = await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Codigo == codigo.Trim().ToUpperInvariant());

        if (pedido is null)
        {
            return NotFound();
        }

        Pedido = pedido;
        return Page();
    }
}
