using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Carrito;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly CafeDbContext _db;
    private readonly CarritoService _carrito;

    public IndexModel(CafeDbContext db, CarritoService carrito)
    {
        _db = db;
        _carrito = carrito;
    }

    public IList<CarritoItem> Items { get; private set; } = new List<CarritoItem>();
    public decimal TotalCop { get; private set; }
    public int TotalUnidades { get; private set; }

    [BindProperty]
    public CheckoutInput Checkout { get; set; } = new();

    public sealed class CheckoutInput
    {
        [Display(Name = "Nombre completo")]
        [Required(ErrorMessage = "Ingresa tu nombre para identificar el pedido.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
        public string NombreCliente { get; set; } = string.Empty;

        [Display(Name = "Teléfono de contacto (opcional)")]
        [StringLength(25, ErrorMessage = "El teléfono no puede superar los 25 caracteres.")]
        public string? TelefonoContacto { get; set; }

        [Display(Name = "Modalidad de entrega")]
        [Required(ErrorMessage = "Selecciona cómo deseas recibir tu pedido.")]
        public ModalidadEntrega ModalidadEntrega { get; set; } = ModalidadEntrega.Domicilio;

        [Display(Name = "Dirección o mesa de entrega")]
        [Required(ErrorMessage = "Indica la dirección exacta o mesa de entrega.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "La ubicación debe tener entre 2 y 120 caracteres.")]
        public string MesaODireccion { get; set; } = string.Empty;

        [Display(Name = "Método de pago")]
        [Required(ErrorMessage = "Selecciona un método de pago.")]
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;

        [Display(Name = "Pago ya realizado (desmarca para Pago Contra-Entrega)")]
        public bool PagoConfirmado { get; set; }

        [Display(Name = "Cuadro de petición especial")]
        [StringLength(300, ErrorMessage = "La petición especial no puede superar los 300 caracteres.")]
        public string? PeticionEspecial { get; set; }

        // Compatibilidad con envíos de formulario que usen Notas
        public string? Notas { get; set; }
    }

    public void OnGet()
    {
        CargarResumen();

        if (User.Identity?.IsAuthenticated == true && string.IsNullOrWhiteSpace(Checkout.NombreCliente))
        {
            Checkout.NombreCliente = User.FindFirstValue("NombreCompleto")
                                     ?? User.Identity.Name
                                     ?? string.Empty;
        }
    }

    public IActionResult OnPostActualizar(int productoId, int cantidad)
    {
        _carrito.ActualizarCantidad(productoId, cantidad);
        TempData["Success"] = cantidad <= 0
            ? "Producto eliminado del carrito."
            : "Cantidad actualizada en el carrito.";
        return RedirectToPage();
    }

    public IActionResult OnPostEliminar(int productoId)
    {
        _carrito.Eliminar(productoId);
        TempData["Success"] = "Producto retirado del carrito.";
        return RedirectToPage();
    }

    public IActionResult OnPostVaciar()
    {
        _carrito.Vaciar();
        TempData["Success"] = "Se vació el carrito.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConfirmarAsync()
    {
        CargarResumen();

        if (Items.Count == 0)
        {
            TempData["Error"] = "Tu carrito está vacío. Agrega productos antes de confirmar el pedido.";
            return RedirectToPage("/Tienda/Index");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var ids = Items.Select(i => i.ProductoId).ToList();
        var productosDb = await _db.Productos
            .Include(p => p.Categoria)
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var detalles = new List<DetallePedido>();
        decimal totalCalculado = 0m;

        foreach (var item in Items)
        {
            if (!productosDb.TryGetValue(item.ProductoId, out var producto)
                || !producto.Disponible
                || (producto.Categoria != null && !producto.Categoria.Activa))
            {
                ModelState.AddModelError(string.Empty, $"El item «{item.Nombre}» ya no está disponible.");
                return Page();
            }

            if (producto.Stock < item.Cantidad)
            {
                ModelState.AddModelError(string.Empty,
                    $"Stock insuficiente para «{producto.Nombre}». Disponible: {producto.Stock} unidades.");
                return Page();
            }

            producto.Stock -= item.Cantidad;
            var subtotal = producto.PrecioCop * item.Cantidad;
            totalCalculado += subtotal;

            detalles.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                NombreProducto = TextoNormalizador.NormalizarMinusculasSinEspeciales(producto.Nombre),
                PrecioUnitarioCop = producto.PrecioCop,
                Cantidad = item.Cantidad
            });
        }

        string codigo;
        do
        {
            var sufijo = Random.Shared.Next(1000, 9999);
            codigo = $"CF-{DateTime.Now:yyyyMMdd}-{sufijo}";
        } while (await _db.Pedidos.AnyAsync(p => p.Codigo == codigo));

        int? usuarioId = null;
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
        {
            if (await _db.Usuarios.AnyAsync(u => u.Id == uid))
            {
                usuarioId = uid;
            }
        }

        var peticionRaw = !string.IsNullOrWhiteSpace(Checkout.PeticionEspecial)
            ? Checkout.PeticionEspecial
            : Checkout.Notas;

        var numeroLlegada = (await _db.Pedidos.MaxAsync(p => (int?)p.NumeroLlegada) ?? 0) + 1;

        var pedido = new Pedido
        {
            NumeroLlegada = numeroLlegada,
            Codigo = codigo,
            UsuarioId = usuarioId,
            NombreCliente = Checkout.NombreCliente.Trim(),
            TelefonoContacto = string.IsNullOrWhiteSpace(Checkout.TelefonoContacto)
                ? null
                : Checkout.TelefonoContacto.Trim(),
            ModalidadEntrega = Checkout.ModalidadEntrega,
            MesaODireccion = Checkout.MesaODireccion.Trim(),
            MetodoPago = Checkout.MetodoPago,
            PagoConfirmado = Checkout.PagoConfirmado,
            PeticionEspecial = string.IsNullOrWhiteSpace(peticionRaw) ? null : peticionRaw.Trim(),
            Estado = EstadoPedido.Pendiente,
            TotalCop = totalCalculado,
            FechaCreacion = DateTime.Now,
            Detalles = detalles
        };

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        _carrito.Vaciar();
        TempData["Success"] = $"¡Orden {pedido.Codigo} registrada como pendiente!";
        return RedirectToPage("/Carrito/Confirmacion", new { codigo = pedido.Codigo });
    }

    private void CargarResumen()
    {
        Items = _carrito.ObtenerItems();
        TotalCop = _carrito.CalcularTotalCop();
        TotalUnidades = Items.Sum(i => i.Cantidad);
    }
}
