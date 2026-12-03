using System.Text.Encodings.Web;
using System.Text.Unicode;
using CafeC.Data;
using CafeC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

// Compatibilidad de DateTime.Today / fechas de formularios con PostgreSQL timestamp without time zone.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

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

builder.Services.AddAuthorization();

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

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(
        UnicodeRanges.BasicLatin,
        UnicodeRanges.Latin1Supplement);
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Index");
    options.Conventions.AllowAnonymousToFolder("/Tienda");
    options.Conventions.AllowAnonymousToFolder("/Carrito");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/Register");
    options.Conventions.AllowAnonymousToPage("/Error");
});

builder.Services.AddDbContext<CafeDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var useInMemory = config.GetValue<bool>("UseInMemoryDatabase");
    if (useInMemory)
    {
        var inMemoryDbName = config["InMemoryDatabaseName"] ?? "CafeCoreTests";
        options.UseInMemoryDatabase(inMemoryDbName);
    }
    else
    {
        var connectionString = config.GetConnectionString("DefaultConnection")
                               ?? "Host=127.0.0.1;Port=5432;Database=cafeteria_db;Username=cafeteria";
        options.UseNpgsql(connectionString, npgsql =>
            npgsql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(2), null));
    }
});

var app = builder.Build();

// Inicializa el esquema en PostgreSQL (o InMemory en pruebas) y carga los datos semilla.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }

    await DbSeeder.SeedAsync(db);

    var tecnicoLegacy = await db.Tecnicos.FirstOrDefaultAsync(t => t.Nombre == "Carlos Mendoza");
    if (tecnicoLegacy is not null)
    {
        tecnicoLegacy.Nombre = "Roberto Vargas";
        await db.SaveChangesAsync();
    }
}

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
app.UseAuthorization();

app.MapRazorPages();

// Alias amigable para el catálogo público de productos.
app.MapGet("/productos", () => Results.Redirect("/Tienda"));

// Validación remota usada por el formulario de mantenimientos (lado del cliente).
app.MapGet("/api/mantenimientos/validar-fecha", async (
    int equipoId,
    string? fecha,
    int? id,
    CafeDbContext db) =>
{
    if (equipoId <= 0 ||
        !DateTime.TryParse(fecha, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var fechaParseada))
    {
        return Results.Json(new { disponible = false, mensaje = "Selecciona un equipo y una fecha válidos." });
    }

    var fechaNormalizada = fechaParseada.Date;
    var existe = await db.Mantenimientos.AnyAsync(m =>
        m.EquipoId == equipoId &&
        m.Fecha.Date == fechaNormalizada &&
        (!id.HasValue || m.Id != id.Value));

    return Results.Json(new
    {
        disponible = !existe,
        mensaje = existe
            ? "Ese equipo ya tiene un mantenimiento registrado en esta fecha."
            : "Fecha disponible."
    });
});

app.Run();

public partial class Program { }
