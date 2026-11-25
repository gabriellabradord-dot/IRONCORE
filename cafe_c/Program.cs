using CafeC.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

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

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/Register");
    options.Conventions.AllowAnonymousToPage("/Error");
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=cafecore.db";

builder.Services.AddDbContext<CafeDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Crea / actualiza la base de datos SQLite al iniciar.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);

    // Limpieza: eliminar nombre de usuario hardcodeado antiguo si existe en datos semilla.
    await db.Database.ExecuteSqlRawAsync(
        "UPDATE Tecnicos SET Nombre = 'Roberto Vargas' WHERE Nombre = 'Carlos Mendoza';");
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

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
