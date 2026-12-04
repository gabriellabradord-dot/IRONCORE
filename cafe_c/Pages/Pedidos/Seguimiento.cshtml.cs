using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CafeC.Pages.Pedidos;

[AllowAnonymous]
public class SeguimientoModel : PageModel
{
    public IActionResult OnGet(string? codigo = null) =>
        RedirectToPage("/ProcesoPedido/Index", new { Codigo = codigo });
}
