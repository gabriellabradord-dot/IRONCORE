using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Pages.Orden;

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

    public IList<CarritoItem> ItemsPanaderia { get; private set; } = new List<CarritoItem>();
    public IList<CarritoItem> ItemsBebidas { get; private set; } = new List<CarritoItem>();
    public IList<CarritoItem> ItemsCafeGrano { get; private set; } = new List<CarritoItem>();

    public decimal SubtotalPanaderiaCop { get; private set; }
    public decimal SubtotalBebidasCop { get; private set; }
    public decimal SubtotalCafeGranoCop { get; private set; }
    public decimal ImpuestoCop { get; private set; }
    public decimal TotalCop { get; private set; }
    public int TotalUnidades { get; private set; }

    [BindProperty]
    public CheckoutInput Checkout { get; set; } = new();

    public sealed class CheckoutInput
    {
        [Display(Name = "Nombre completo")]
        [Required(ErrorMessage = "Ingresa tu nombre para preparar la orden.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
        public string NombreCliente { get; set; } = string.Empty;

        [Display(Name = "Teléfono de contacto")]
        [StringLength(25, ErrorMessage = "El teléfono no puede superar los 25 caracteres.")]
        public string? TelefonoContacto { get; set; }

        [Display(Name = "Modalidad de entrega")]
        [Required(ErrorMessage = "Selecciona cómo recibirás tu orden.")]
        public ModalidadEntrega ModalidadEntrega { get; set; } = ModalidadEntrega.Domicilio;

        [Display(Name = "Dirección o mesa de entrega")]
        [Required(ErrorMessage = "Indica la dirección exacta o mesa de entrega.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "La ubicación debe tener entre 2 y 120 caracteres.")]
        public string MesaODireccion { get; set; } = string.Empty;

        [Display(Name = "Método de pago")]
        [Required(ErrorMessage = "Selecciona un método de pago.")]
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;

        [Display(Name = "Petición especial (máx. 120 caracteres)")]
        [StringLength(120, ErrorMessage = "La petición especial no puede superar los 120 caracteres.")]
        public string? PeticionEspecial { get; set; }

        // Datos ficticios de la tarjeta (solo demostración, no se persisten).
        public string? TarjetaNumero { get; set; }
        public string? TarjetaTitular { get; set; }
        public string? TarjetaVencimiento { get; set; }
        public string? TarjetaCvv { get; set; }
    }

    public IActionResult OnGet()
    {
        if (User.IsInRole(nameof(RolUsuario.Administrador)))
        {
            return RedirectToPage("/Admin/Index");
        }

        CargarResumen();

        if (User.Identity?.IsAuthenticated == true && string.IsNullOrWhiteSpace(Checkout.NombreCliente))
        {
            Checkout.NombreCliente = User.FindFirstValue("NombreCompleto")
                                     ?? User.Identity.Name
                                     ?? string.Empty;
        }

        return Page();
    }

    public IActionResult OnPostActualizar(string lineaId, int cantidad)
    {
        _orden.ActualizarCantidadLinea(lineaId, cantidad);
        TempData["Success"] = cantidad <= 0
            ? "Item retirado de tu orden."
            : "Cantidad actualizada en tu orden.";
        return RedirectToPage();
    }

    public IActionResult OnPostEliminar(string lineaId)
    {
        _orden.EliminarLinea(lineaId);
        TempData["Success"] = "Item retirado de tu orden.";
        return RedirectToPage();
    }

    public IActionResult OnPostVaciar()
    {
        _orden.Vaciar();
        TempData["Success"] = "Tu orden quedó vacía.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConfirmarAsync()
    {
        CargarResumen();

        if (TotalUnidades == 0)
        {
            TempData["Error"] = "Tu orden está vacía. Elige algo de panadería, bebidas o café-grano.";
            return RedirectToPage();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var esPagoTarjeta = Checkout.MetodoPago == MetodoPago.Tarjeta;
        if (esPagoTarjeta)
        {
            if (string.IsNullOrWhiteSpace(Checkout.TarjetaNumero)
                || Checkout.TarjetaNumero.Trim().Length < 12
                || string.IsNullOrWhiteSpace(Checkout.TarjetaTitular)
                || string.IsNullOrWhiteSpace(Checkout.TarjetaVencimiento)
                || string.IsNullOrWhiteSpace(Checkout.TarjetaCvv))
            {
                ModelState.AddModelError(string.Empty, "Completa los datos ficticios de la tarjeta o usa «Generar ejemplo».");
                return Page();
            }
        }

        var items = _orden.ObtenerItems();
        var ids = items.Select(i => i.ProductoId).Distinct().ToList();
        var productosDb = await _db.Productos
            .Include(p => p.Categoria)
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var detalles = new List<DetallePedido>();
        decimal subtotalPanaderia = 0m;
        decimal subtotalBebidas = 0m;
        decimal subtotalGrano = 0m;

        foreach (var item in items)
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

            switch (item.Seccion.ToLowerInvariant())
            {
                case "panaderia":
                    subtotalPanaderia += item.SubtotalCop;
                    break;
                case "cafe-grano":
                    subtotalGrano += item.SubtotalCop;
                    break;
                default:
                    subtotalBebidas += item.SubtotalCop;
                    break;
            }

            detalles.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                Seccion = item.Seccion.ToLowerInvariant(),
                NombreProducto = TextoNormalizador.NormalizarMinusculasSinEspeciales(producto.Nombre),
                Configuracion = item.Configuracion,
                ComentarioItem = item.ComentarioItem,
                PrecioUnitarioCop = item.PrecioUnitarioCop,
                Cantidad = item.Cantidad
            });
        }

        var subtotal = subtotalPanaderia + subtotalBebidas + subtotalGrano;
        var impuesto = Math.Round(subtotal * CarritoService.TasaImpuesto, 0, MidpointRounding.AwayFromZero);

        var numeroLlegada = (await _db.Pedidos.MaxAsync(p => (int?)p.NumeroLlegada) ?? 0) + 1;

        string codigo;
        do
        {
            var sufijo = Random.Shared.Next(1000, 9999);
            codigo = $"CF-{DateTime.Now:yyyyMMdd}-{sufijo}";
        } while (await _db.Pedidos.AnyAsync(p => p.Codigo == codigo));

        int? usuarioId = null;
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)
            && await _db.Usuarios.AnyAsync(u => u.Id == uid))
        {
            usuarioId = uid;
        }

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
            MetodoPago = esPagoTarjeta ? MetodoPago.Tarjeta : MetodoPago.Efectivo,
            EstadoPago = esPagoTarjeta ? "pago" : "pago-contra-entrega",
            PagoConfirmado = esPagoTarjeta,
            PeticionEspecial = string.IsNullOrWhiteSpace(Checkout.PeticionEspecial)
                ? null
                : Checkout.PeticionEspecial.Trim(),
            Estado = EstadoPedido.Pendiente,
            SubtotalPanaderiaCop = subtotalPanaderia,
            SubtotalBebidasCop = subtotalBebidas,
            SubtotalCafeGranoCop = subtotalGrano,
            ImpuestoCop = impuesto,
            TotalCop = subtotal + impuesto,
            FechaCreacion = DateTime.Now,
            Detalles = detalles
        };

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        _orden.Vaciar();

        return RedirectToPage("/Orden/Confirmacion", new { codigo = pedido.Codigo });
    }

    private void CargarResumen()
    {
        ItemsPanaderia = _orden.ObtenerPorSeccion("panaderia");
        ItemsBebidas = _orden.ObtenerPorSeccion("bebidas");
        ItemsCafeGrano = _orden.ObtenerPorSeccion("cafe-grano");

        SubtotalPanaderiaCop = ItemsPanaderia.Sum(i => i.SubtotalCop);
        SubtotalBebidasCop = ItemsBebidas.Sum(i => i.SubtotalCop);
        SubtotalCafeGranoCop = ItemsCafeGrano.Sum(i => i.SubtotalCop);
        ImpuestoCop = _orden.CalcularImpuestoCop();
        TotalCop = _orden.CalcularTotalConImpuestoCop();
        TotalUnidades = ItemsPanaderia.Sum(i => i.Cantidad)
                        + ItemsBebidas.Sum(i => i.Cantidad)
                        + ItemsCafeGrano.Sum(i => i.Cantidad);
    }
}
