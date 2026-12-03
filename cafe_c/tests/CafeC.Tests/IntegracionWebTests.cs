using System.Net;
using System.Text.RegularExpressions;
using CafeC.Data;
using CafeC.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CafeC.Tests;

public class IntegracionWebTests
{
    private static WebApplicationFactory<Program> CrearFactory(string dbName)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("UseInMemoryDatabase", "true");
            builder.UseSetting("InMemoryDatabaseName", dbName);
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["UseInMemoryDatabase"] = "true",
                    ["InMemoryDatabaseName"] = dbName
                });
            });
        });
    }

    private static string ExtraerVerificationToken(string html)
    {
        var match = Regex.Match(
            html,
            @"name=""__RequestVerificationToken""\s+type=""hidden""\s+value=""([^""]+)""",
            RegexOptions.IgnoreCase);
        Assert.True(match.Success, "No se encontró el token antiforgery en el formulario HTML.");
        return match.Groups[1].Value;
    }

    [Fact]
    public async Task PortadaYCatalogoPublico_RespondenConProductosEnCop()
    {
        using var factory = CrearFactory($"Catalogo_{Guid.NewGuid():N}");
        using var client = factory.CreateClient();

        var homeResp = await client.GetAsync("/");
        var homeHtml = await homeResp.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, homeResp.StatusCode);
        Assert.Contains("CAFÉCORE", homeHtml);
        Assert.Contains("COP", homeHtml);

        var tiendaResp = await client.GetAsync("/Tienda?Buscar=Huila");
        var tiendaHtml = await tiendaResp.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, tiendaResp.StatusCode);
        Assert.Contains("Espresso Doble Origen Huila", tiendaHtml);
        Assert.Contains("$ 6.500 COP", tiendaHtml);

        var detalleResp = await client.GetAsync("/Tienda/Detalle/1");
        Assert.Equal(HttpStatusCode.OK, detalleResp.StatusCode);
    }

    [Fact]
    public async Task FlujoCarritoYPedido_CreaPedidoYDescuentaStock()
    {
        var dbName = $"Carrito_{Guid.NewGuid():N}";
        using var factory = CrearFactory(dbName);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });

        // 1. Obtener token desde la tienda y agregar producto #1 (stock inicial 60)
        var tiendaHtml = await client.GetStringAsync("/Tienda");
        var tokenTienda = ExtraerVerificationToken(tiendaHtml);

        var addResp = await client.PostAsync("/Tienda?handler=AgregarCarrito", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "1",
            ["cantidad"] = "2",
            ["__RequestVerificationToken"] = tokenTienda
        }));
        Assert.Equal(HttpStatusCode.OK, addResp.StatusCode);

        // 2. Ir al carrito y confirmar el pedido
        var carritoHtml = await client.GetStringAsync("/Carrito");
        Assert.Contains("Espresso Doble Origen Huila", carritoHtml);
        var tokenCarrito = ExtraerVerificationToken(carritoHtml);

        var confirmarResp = await client.PostAsync("/Carrito?handler=Confirmar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Checkout.NombreCliente"] = "Laura Martínez",
            ["Checkout.MesaODireccion"] = "Mesa 7",
            ["Checkout.MetodoPago"] = nameof(MetodoPago.NequiDaviplata),
            ["Checkout.Notas"] = "Sin azúcar",
            ["__RequestVerificationToken"] = tokenCarrito
        }));
        var confirmacionHtml = await confirmarResp.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, confirmarResp.StatusCode);
        Assert.Contains("Laura Martínez", confirmacionHtml);
        Assert.Contains("$ 13.000 COP", confirmacionHtml);

        // 3. Verificar en base de datos el pedido creado y el descuento de stock
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
        var pedido = await db.Pedidos.Include(p => p.Detalles).FirstOrDefaultAsync();
        var producto = await db.Productos.FindAsync(1);

        Assert.NotNull(pedido);
        Assert.Equal(13000m, pedido!.TotalCop);
        Assert.Single(pedido.Detalles);
        Assert.Equal(58, producto!.Stock);
    }

    [Fact]
    public async Task AdminProductos_RequiereAutenticacionYPermiteCrudCompleto()
    {
        var dbName = $"Admin_{Guid.NewGuid():N}";
        using var factory = CrearFactory(dbName);

        // 1. Visitante anónimo redirigido a Login
        using var anonClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var anonResp = await anonClient.GetAsync("/Admin/Productos");
        Assert.Equal(HttpStatusCode.Redirect, anonResp.StatusCode);
        Assert.Contains("/Account/Login", anonResp.Headers.Location?.ToString());

        // 2. Iniciar sesión como administrador
        using var adminClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });

        var loginHtml = await adminClient.GetStringAsync("/Account/Login");
        var loginToken = ExtraerVerificationToken(loginHtml);

        var loginResp = await adminClient.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.Usuario"] = "admin",
            ["Input.Contrasena"] = "12345",
            ["__RequestVerificationToken"] = loginToken
        }));
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

        // 3. Crear un producto nuevo en COP
        var crearHtml = await adminClient.GetStringAsync("/Admin/Productos/Crear");
        var crearToken = ExtraerVerificationToken(crearHtml);

        var crearResp = await adminClient.PostAsync("/Admin/Productos/Crear", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Producto.Nombre"] = "Almojábana Campesina",
            ["Producto.CategoriaId"] = "3",
            ["Producto.PrecioCop"] = "5200",
            ["Producto.Stock"] = "30",
            ["Producto.Disponible"] = "true",
            ["Producto.Destacado"] = "false",
            ["Producto.Descripcion"] = "Almojábana recién horneada con queso campesino fresco.",
            ["__RequestVerificationToken"] = crearToken
        }));
        var listadoHtml = await crearResp.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, crearResp.StatusCode);
        Assert.Contains("Almojábana Campesina", listadoHtml);
        Assert.Contains("$ 5.200 COP", listadoHtml);

        int nuevoId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var creado = await db.Productos.FirstOrDefaultAsync(p => p.Nombre == "Almojábana Campesina");
            Assert.NotNull(creado);
            nuevoId = creado!.Id;
        }

        // 4. Editar el precio COP del producto creado
        var editarHtml = await adminClient.GetStringAsync($"/Admin/Productos/Editar/{nuevoId}");
        var editarToken = ExtraerVerificationToken(editarHtml);

        var editarResp = await adminClient.PostAsync($"/Admin/Productos/Editar/{nuevoId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Producto.Id"] = nuevoId.ToString(),
            ["Producto.Nombre"] = "Almojábana Campesina Especial",
            ["Producto.CategoriaId"] = "3",
            ["Producto.PrecioCop"] = "5900",
            ["Producto.Stock"] = "25",
            ["Producto.Disponible"] = "true",
            ["Producto.Destacado"] = "true",
            ["Producto.Descripcion"] = "Almojábana recién horneada con queso campesino doble crema.",
            ["__RequestVerificationToken"] = editarToken
        }));
        var editadoListado = await editarResp.Content.ReadAsStringAsync();
        Assert.Contains("Almojábana Campesina Especial", editadoListado);
        Assert.Contains("$ 5.900 COP", editadoListado);

        // 5. Eliminar el producto creado
        var eliminarHtml = await adminClient.GetStringAsync($"/Admin/Productos/Eliminar/{nuevoId}");
        var eliminarToken = ExtraerVerificationToken(eliminarHtml);

        var eliminarResp = await adminClient.PostAsync($"/Admin/Productos/Eliminar/{nuevoId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = eliminarToken
        }));
        Assert.Equal(HttpStatusCode.OK, eliminarResp.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var eliminado = await db.Productos.FindAsync(nuevoId);
            Assert.Null(eliminado);
        }
    }
}
