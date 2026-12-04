using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using CafeC.Data;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "CafeCore.Auth";
        options.Cookie.HttpOnly = true;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(nameof(RolUsuario.Administrador)));
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "CafeCore.Carrito";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(6);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CarritoService>();
builder.Services.AddScoped<ComprobantePdfService>();

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(
        UnicodeRanges.BasicLatin,
        UnicodeRanges.Latin1Supplement);
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
});

builder.Services.AddDbContext<CafeDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var useInMemory = config.GetValue<bool>("UseInMemoryDatabase");

    if (useInMemory)
    {
        var inMemoryDbName = config["InMemoryDatabaseName"] ?? "CafeCoreTests";
        options.UseInMemoryDatabase(inMemoryDbName);
    }
    else
    {
        var rawConnection = config.GetConnectionString("DefaultConnection")
                            ?? "Data Source=database/cafeteria.sqlite";
        var sqliteBuilder = new SqliteConnectionStringBuilder(rawConnection)
        {
            ForeignKeys = true
        };

        if (!Path.IsPathRooted(sqliteBuilder.DataSource))
        {
            sqliteBuilder.DataSource = Path.GetFullPath(
                Path.Combine(env.ContentRootPath, sqliteBuilder.DataSource));
        }

        options.UseSqlite(sqliteBuilder.ToString());
    }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
// Valida el token entrante (Bearer, X-Auth-Token, ?token= o cookie CafeCore.Token) contra SQLite.
app.UseMiddleware<TokenAccesoMiddleware>();
app.UseAuthorization();

app.MapRazorPages();

// Alias amigable para el catálogo público de productos.
app.MapGet("/productos", () => Results.Redirect("/Tienda"));

// API pública de consulta rápida del catálogo (items en minúsculas y sin caracteres especiales).
app.MapGet("/api/catalogo", async (CafeDbContext db) =>
{
    var productos = await db.Productos
        .AsNoTracking()
        .Include(p => p.Categoria)
        .Where(p => p.Disponible && (p.Categoria == null || p.Categoria.Activa))
        .OrderByDescending(p => p.Destacado)
        .ThenBy(p => p.Nombre)
        .Select(p => new
        {
            p.Id,
            p.Nombre,
            p.Descripcion,
            p.PrecioCop,
            PrecioFormateado = p.PrecioCop.ToCop(),
            p.Stock,
            p.Destacado,
            Categoria = p.Categoria != null ? p.Categoria.Nombre : "Cafetería"
        })
        .ToListAsync();

    return Results.Ok(productos);
});

// API pública para consultar el estado de un pedido por su código.
app.MapGet("/api/pedidos/{codigo}", async (string codigo, CafeDbContext db) =>
{
    var codigoNormalizado = codigo.Trim().ToUpperInvariant();
    var pedido = await db.Pedidos
        .AsNoTracking()
        .Include(p => p.Detalles)
        .Include(p => p.Repartidor)
        .FirstOrDefaultAsync(p => p.Codigo.ToUpper() == codigoNormalizado);

    if (pedido is null)
    {
        return Results.NotFound(new { mensaje = $"No existe un pedido con el código {codigoNormalizado}." });
    }

    return Results.Ok(new
    {
        pedido.Codigo,
        pedido.NombreCliente,
        Modalidad = pedido.ModalidadEntrega.ToDisplayName(),
        Direccion = pedido.MesaODireccion,
        MetodoPago = pedido.MetodoPago.ToDisplayName(),
        pedido.PagoConfirmado,
        Estado = pedido.Estado.ToDisplayName(),
        pedido.PeticionEspecial,
        Repartidor = pedido.Repartidor is null ? null : new
        {
            pedido.Repartidor.Codigo,
            pedido.Repartidor.Nombre,
            pedido.Repartidor.Telefono,
            pedido.Repartidor.Vehiculo
        },
        pedido.ComprobanteGeneradoRuta,
        pedido.ComprobanteAnexadoRuta,
        pedido.TotalCop,
        TotalFormateado = pedido.TotalFormateado,
        pedido.FechaCreacion,
        Detalles = pedido.Detalles.Select(d => new
        {
            d.NombreProducto,
            d.Cantidad,
            d.PrecioUnitarioCop,
            d.SubtotalCop,
            d.SubtotalFormateado
        })
    });
});

// =========================================================================
// Endpoints protegidos por Token de Administrador (/api/admin/*)
// Acceso a: pedidos pendientes, gastos mensuales y stock de marcas de café.
// =========================================================================
app.MapGet("/api/admin/ordenes-pendientes", async (CafeDbContext db) =>
{
    var pendientes = await db.Pedidos
        .AsNoTracking()
        .Include(p => p.Detalles)
        .Where(p => p.Estado == EstadoPedido.Pendiente)
        .OrderBy(p => p.FechaCreacion)
        .Select(p => new
        {
            Estado = "orden pendiente",
            NumeroOrden = p.Codigo,
            PrecioCop = p.TotalCop,
            PrecioFormateado = p.TotalCop.ToCop(),
            p.PagoConfirmado,
            PeticionEspecial = p.PeticionEspecial ?? "",
            Direccion = p.MesaODireccion,
            Items = p.Detalles.Select(d => new
            {
                Nombre = d.NombreProducto,
                d.Cantidad,
                d.PrecioUnitarioCop
            })
        })
        .ToListAsync();

    return Results.Ok(pendientes);
});

app.MapGet("/api/admin/gastos-mensuales", async (CafeDbContext db) =>
{
    var gastos = await db.GastosMensuales
        .AsNoTracking()
        .OrderByDescending(g => g.Anio)
        .ThenByDescending(g => g.Mes)
        .ThenByDescending(g => g.Id)
        .ToListAsync();

    return Results.Ok(new
    {
        TotalGastosCop = gastos.Sum(g => g.MontoCop),
        TotalFormateado = gastos.Sum(g => g.MontoCop).ToCop(),
        Registros = gastos
    });
});

app.MapGet("/api/admin/stock-cafe", async (CafeDbContext db) =>
{
    var stock = await db.StockMarcasCafe
        .AsNoTracking()
        .OrderBy(s => s.Marca)
        .ToListAsync();

    return Results.Ok(stock);
});

app.Run();

public partial class Program { }
