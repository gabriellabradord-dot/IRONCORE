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
            TempData["Error"] = "Tu orden está vacía. Elige productos de panadería, bebidas o café-grano.";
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
                ModelState.AddModelError(string.Empty, "Completa los datos ficticios de la tarjeta o presiona «Generar ejemplo».");
                return Page();
            }
        }

        var items = _orden.ObtenerItems();
        var ids = items.Select(i => i.ProductoId).Distinct().ToList();
        var productosDb = await _db.Productos
            .Include(p => p.Categoria)
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        // Validar disponibilidad total agrupada por ProductoId antes de descontar stock
        foreach (var grupo in items.GroupBy(i => i.ProductoId))
        {
            var cantidadTotalRequerida = grupo.Sum(x => x.Cantidad);
            if (!productosDb.TryGetValue(grupo.Key, out var prod)
                || !prod.Disponible
                || (prod.Categoria != null && !prod.Categoria.Activa))
            {
                ModelState.AddModelError(string.Empty, $"El item «{grupo.First().Nombre}» ya no está disponible.");
                return Page();
            }

            if (prod.Stock < cantidadTotalRequerida)
            {
                ModelState.AddModelError(string.Empty,
                    $"Stock insuficiente para «{prod.Nombre}». Disponible: {prod.Stock} unidades.");
                return Page();
            }
        }

        var detallesPedido = new List<DetallePedido>();
        var detallesOrdenCliente = new List<DetalleOrdenCliente>();
        decimal subtotalPanaderia = 0m;
        decimal subtotalBebidas = 0m;
        decimal subtotalGrano = 0m;

        foreach (var item in items)
        {
            var producto = productosDb[item.ProductoId];
            producto.Stock -= item.Cantidad;

            var seccionNorm = item.Seccion.ToLowerInvariant();
            switch (seccionNorm)
            {
                case "panaderia":
                    subtotalPanaderia += item.SubtotalCop;
                    break;
                case "cafe-grano":
                    subtotalGrano += item.SubtotalCop;
                    break;
                default:
                    seccionNorm = "bebidas";
                    subtotalBebidas += item.SubtotalCop;
                    break;
            }

            var nombreLimpio = TextoNormalizador.NormalizarMinusculasSinEspeciales(producto.Nombre);

            detallesOrdenCliente.Add(new DetalleOrdenCliente
            {
                ProductoId = producto.Id,
                Seccion = seccionNorm,
                NombreProducto = nombreLimpio,
                Configuracion = item.Configuracion,
                ComentarioItem = item.ComentarioItem,
                PrecioUnitarioCop = item.PrecioUnitarioCop,
                Cantidad = item.Cantidad
            });

            detallesPedido.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                Seccion = seccionNorm,
                NombreProducto = nombreLimpio,
                Configuracion = item.Configuracion,
                ComentarioItem = item.ComentarioItem,
                PrecioUnitarioCop = item.PrecioUnitarioCop,
                Cantidad = item.Cantidad
            });
        }

        var subtotal = subtotalPanaderia + subtotalBebidas + subtotalGrano;
        var impuesto = Math.Round(subtotal * CarritoService.TasaImpuesto, 0, MidpointRounding.AwayFromZero);
        var totalFinal = subtotal + impuesto;

        int? usuarioId = null;
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)
            && await _db.Usuarios.AnyAsync(u => u.Id == uid))
        {
            usuarioId = uid;
        }

        // 1. Confirmar primero la fila en OrdenesCliente (tabla de orden del cliente)
        var claveSesion = _orden.ObtenerClaveSesionOrden();
        var ordenCliente = await _db.OrdenesCliente
            .Include(o => o.Detalles)
            .FirstOrDefaultAsync(o => o.ClaveSesion == claveSesion && o.EstadoOrden == "EnArmado");

        if (ordenCliente is null)
        {
            ordenCliente = new OrdenCliente
            {
                ClaveSesion = claveSesion,
                UsuarioId = usuarioId,
                Detalles = detallesOrdenCliente
            };
            _db.OrdenesCliente.Add(ordenCliente);
        }
        else
        {
            ordenCliente.UsuarioId = usuarioId ?? ordenCliente.UsuarioId;
            _db.DetallesOrdenCliente.RemoveRange(ordenCliente.Detalles);
            ordenCliente.Detalles = detallesOrdenCliente;
        }

        ordenCliente.EstadoOrden = "Confirmada";
        ordenCliente.SubtotalPanaderiaCop = subtotalPanaderia;
        ordenCliente.SubtotalBebidasCop = subtotalBebidas;
        ordenCliente.SubtotalCafeGranoCop = subtotalGrano;
        ordenCliente.ImpuestoCop = impuesto;
        ordenCliente.TotalCop = totalFinal;
        ordenCliente.FechaActualizacion = DateTime.Now;
        ordenCliente.FechaConfirmacion = DateTime.Now;

        await _db.SaveChangesAsync();

        // 2. Solo al quedar confirmada OrdenesCliente, se conecta y crea el registro en Pedidos (pedidos pendientes)
        var numeroLlegada = (await _db.Pedidos.MaxAsync(p => (int?)p.NumeroLlegada) ?? 0) + 1;

        string codigo;
        do
        {
            var sufijo = Random.Shared.Next(1000, 9999);
            codigo = $"CF-{DateTime.Now:yyyyMMdd}-{sufijo}";
        } while (await _db.Pedidos.AnyAsync(p => p.Codigo == codigo));

        var peticionLimpia = string.IsNullOrWhiteSpace(Checkout.PeticionEspecial)
            ? null
            : (Checkout.PeticionEspecial.Trim().Length > 120
                ? Checkout.PeticionEspecial.Trim()[..120]
                : Checkout.PeticionEspecial.Trim());

        var pedido = new Pedido
        {
            OrdenClienteId = ordenCliente.Id,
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
            PeticionEspecial = peticionLimpia,
            Estado = EstadoPedido.Pendiente,
            SubtotalPanaderiaCop = subtotalPanaderia,
            SubtotalBebidasCop = subtotalBebidas,
            SubtotalCafeGranoCop = subtotalGrano,
            ImpuestoCop = impuesto,
            TotalCop = totalFinal,
            FechaCreacion = DateTime.Now,
            Detalles = detallesPedido
        };

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        _orden.RegistrarPedidoDelCliente(pedido.Codigo);
        _orden.Vaciar(limpiarBorradorBd: false);
        _orden.ReiniciarClaveSesionOrden();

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
