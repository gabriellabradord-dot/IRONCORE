using System.Net;
using System.Net.Http.Headers;
using System.Text;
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
    private const string AdminToken = "adm_shield_cafecore_master_2026";
    private const string ClienteToken = "cli_tienda_camila_demo_2026";
    private const string AdminEmail = "admindelcofe@gmail.com";
    private const string AdminPass = "3103042504@g";

    private sealed class SqliteTestScope : IDisposable
    {
        public string TempDbPath { get; }
        public WebApplicationFactory<Program> Factory { get; }

        public SqliteTestScope()
        {
            var baseDir = AppContext.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", ".."));
            var sourceDb = Path.Combine(projectRoot, "database", "cafeteria.sqlite");
            Assert.True(File.Exists(sourceDb), $"No se encontró la base SQLite en {sourceDb}");

            TempDbPath = Path.Combine(Path.GetTempPath(), $"cafeteria_test_{Guid.NewGuid():N}.sqlite");
            File.Copy(sourceDb, TempDbPath, overwrite: true);

            Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["UseInMemoryDatabase"] = "false",
                        ["ConnectionStrings:DefaultConnection"] = $"Data Source={TempDbPath}"
                    });
                });
            });
        }

        public void Dispose()
        {
            Factory.Dispose();
            foreach (var suffix in new[] { "", "-shm", "-wal" })
            {
                var p = TempDbPath + suffix;
                if (File.Exists(p))
                {
                    try { File.Delete(p); } catch { }
                }
            }
        }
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
    public async Task SeguridadCredencialesYTokens_Rechaza12345_ValidaAdminCorreoYCamilaFalso()
    {
        using var testScope = new SqliteTestScope();

        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var admin = await db.Usuarios.Include(u => u.Tokens).FirstAsync(u => u.Rol == RolUsuario.Administrador);
            var camila = await db.Usuarios.Include(u => u.Tokens).FirstAsync(u => u.NombreUsuario == "camila");

            Assert.Equal("admindelcofe@gmail.com", admin.Email);
            Assert.False(SeguridadPassword.Verificar("12345", admin.Contrasena));
            Assert.True(SeguridadPassword.Verificar("3103042504@g", admin.Contrasena));

            Assert.Contains("falso", camila.Email);
            Assert.False(SeguridadPassword.Verificar("12345", camila.Contrasena));

            var tokenAdmin = admin.Tokens.Single();
            var tokenCamila = camila.Tokens.Single();
            Assert.Equal(TokenAcceso.CredencialAdmin, tokenAdmin.TipoCredencial);
            Assert.NotNull(tokenAdmin.ClaveFirma);
            Assert.Equal(TokenAcceso.CredencialCliente, tokenCamila.TipoCredencial);
            Assert.Null(tokenCamila.ClaveFirma);
        }

        // Login HTTP con 12345 debe fallar; con admindelcofe@gmail.com + 3103042504@g entra a /Admin
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false
        });

        var loginHtml = await client.GetStringAsync("/Account/Login");
        var csrf = ExtraerVerificationToken(loginHtml);

        var fallo = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.Usuario"] = AdminEmail,
            ["Input.Contrasena"] = "12345",
            ["__RequestVerificationToken"] = csrf
        }));
        Assert.Equal(HttpStatusCode.OK, fallo.StatusCode); // permanece en Login con error

        var exito = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.Usuario"] = AdminEmail,
            ["Input.Contrasena"] = AdminPass,
            ["__RequestVerificationToken"] = csrf
        }));
        Assert.Equal(HttpStatusCode.Redirect, exito.StatusCode);
        Assert.Contains("/Admin", exito.Headers.Location?.ToString());
    }

    [Fact]
    public async Task CrearUsuario_RegistraConHashYPermiteHacerPedidoEnlazandoOrdenesClienteConPedidos()
    {
        using var testScope = new SqliteTestScope();
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });

        // 1. Crear usuario nuevo desde /Account/Register
        var regHtml = await client.GetStringAsync("/Account/Register");
        var regToken = ExtraerVerificationToken(regHtml);

        var regResp = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Input.NombreCompleto"] = "Valentina Morales",
            ["Input.Email"] = "valentina.nueva@correo-falso.test",
            ["Input.Contrasena"] = "ClaveSegura#2026",
            ["Input.ConfirmarContrasena"] = "ClaveSegura#2026",
            ["__RequestVerificationToken"] = regToken
        }));
        Assert.Equal(HttpStatusCode.OK, regResp.StatusCode);

        int pedidosAntes;
        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            pedidosAntes = await db.Pedidos.CountAsync();
            var creado = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == "valentina.nueva@correo-falso.test");
            Assert.NotNull(creado);
            Assert.StartsWith("pbkdf2$sha256$", creado!.Contrasena);
        }

        // 2. Añadir un pan caliente desde Panadería -> debe estar en OrdenesCliente ('EnArmado') pero NO en Pedidos
        var panHtml = await client.GetStringAsync("/Panaderia");
        var panToken = ExtraerVerificationToken(panHtml);

        var addPan = await client.PostAsync("/Panaderia?handler=Agregar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "1",
            ["cantidad"] = "2",
            ["temperatura"] = "caliente",
            ["sabor"] = "queso costeno tradicional",
            ["comentario"] = "bien caliente",
            ["comprarAhora"] = "true",
            ["__RequestVerificationToken"] = panToken
        }));
        Assert.Equal(HttpStatusCode.OK, addPan.StatusCode);

        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            Assert.Equal(pedidosAntes, await db.Pedidos.CountAsync());
            Assert.True(await db.OrdenesCliente.AnyAsync(o => o.EstadoOrden == "EnArmado" && o.Usuario != null && o.Usuario.Email == "valentina.nueva@correo-falso.test"));
        }

        // 3. Confirmar La Orden -> OrdenesCliente pasa a 'Confirmada' y recién ahí se crea y conecta Pedidos
        var ordenHtml = await client.GetStringAsync("/Orden");
        var ordenToken = ExtraerVerificationToken(ordenHtml);

        var confirmarOrden = await client.PostAsync("/Orden?handler=Confirmar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Checkout.NombreCliente"] = "Valentina Morales",
            ["Checkout.TelefonoContacto"] = "3009988776",
            ["Checkout.ModalidadEntrega"] = nameof(ModalidadEntrega.Domicilio),
            ["Checkout.MesaODireccion"] = "Cra 43A # 10-50 Apto 901",
            ["Checkout.MetodoPago"] = nameof(MetodoPago.Efectivo),
            ["Checkout.PeticionEspecial"] = "alergico a las nueces",
            ["__RequestVerificationToken"] = ordenToken
        }));
        var confirmacionHtml = await confirmarOrden.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, confirmarOrden.StatusCode);
        Assert.Contains("¡Gracias por tu compra!", confirmacionHtml);

        int pedidoId;
        string codigoPedido;
        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var nuevoPedido = await db.Pedidos.Include(p => p.OrdenCliente).OrderByDescending(p => p.Id).FirstAsync();
            Assert.Equal(pedidosAntes + 1, await db.Pedidos.CountAsync());
            Assert.NotNull(nuevoPedido.OrdenCliente);
            Assert.Equal("Confirmada", nuevoPedido.OrdenCliente!.EstadoOrden);
            Assert.Equal("pago-contra-entrega", nuevoPedido.EstadoPago);
            pedidoId = nuevoPedido.Id;
            codigoPedido = nuevoPedido.Codigo;
        }

        // 4. Flujo de Admin: Aceptar -> Confirmar -> Asignar Delivery -> Anexar PDF y Enviar -> Notificaciones y Descarga en ProcesoPedido
        using var adminClient = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });
        var adminPedidosHtml1 = await adminClient.GetStringAsync($"/Admin/Pedidos?token={AdminToken}");
        var csrf1 = ExtraerVerificationToken(adminPedidosHtml1);

        // 4a. Admin Acepta la orden -> Notificación 1 ("Aceptada")
        var aceptarResp = await adminClient.PostAsync("/Admin/Pedidos?handler=AceptarOrden", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["pedidoId"] = pedidoId.ToString(),
            ["__RequestVerificationToken"] = csrf1
        }));
        var adminPedidosHtml2 = await aceptarResp.Content.ReadAsStringAsync();
        var procesoHtml1 = await client.GetStringAsync("/ProcesoPedido");
        Assert.Contains("Orden aceptada por la cafetería", procesoHtml1);

        // 4b. Admin Confirma la orden -> Notificación 2 ("Confirmada")
        var csrf2 = ExtraerVerificationToken(adminPedidosHtml2);
        var confResp = await adminClient.PostAsync("/Admin/Pedidos?handler=ConfirmarOrden", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["pedidoId"] = pedidoId.ToString(),
            ["pagoConfirmado"] = "false",
            ["peticionEspecial"] = "alergico a las nueces",
            ["__RequestVerificationToken"] = csrf2
        }));
        var adminPedidosHtml3 = await confResp.Content.ReadAsStringAsync();
        var procesoHtml2 = await client.GetStringAsync("/ProcesoPedido");
        Assert.Contains("Orden confirmada para despacho", procesoHtml2);

        // 4c. Admin asigna delivery #1 y genera PDF
        var csrf3 = ExtraerVerificationToken(adminPedidosHtml3);
        var asigResp = await adminClient.PostAsync("/Admin/Pedidos?handler=AsignarDelivery", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["pedidoId"] = pedidoId.ToString(),
            ["repartidorId"] = "1",
            ["__RequestVerificationToken"] = csrf3
        }));
        var adminPedidosHtml4 = await asigResp.Content.ReadAsStringAsync();
        var pdfGenerado = await adminClient.GetByteArrayAsync($"/Admin/Pedidos?handler=DescargarPdf&pedidoId={pedidoId}");

        // 4d. Admin anexa el PDF y envía -> Notificación 3 ("Enviada") y el cliente ya puede descargar su comprobante
        var csrf4 = ExtraerVerificationToken(adminPedidosHtml4);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new StringContent(pedidoId.ToString()), "pedidoId");
        multipart.Add(new StringContent(csrf4), "__RequestVerificationToken");
        var pdfPart = new ByteArrayContent(pdfGenerado);
        pdfPart.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        multipart.Add(pdfPart, "archivoComprobante", $"comprobante-{codigoPedido}.pdf");

        var enviarResp = await adminClient.PostAsync("/Admin/Pedidos?handler=AnexarYEnviar", multipart);
        Assert.Equal(HttpStatusCode.OK, enviarResp.StatusCode);

        var procesoFinalHtml = await client.GetStringAsync("/ProcesoPedido");
        Assert.Contains("¡Tu pedido fue enviado!", procesoFinalHtml);
        Assert.Contains("Descargar mi orden / comprobante (PDF)", procesoFinalHtml);

        var descargaCliente = await client.GetAsync($"/ProcesoPedido?handler=DescargarComprobante&codigo={codigoPedido}");
        Assert.Equal(HttpStatusCode.OK, descargaCliente.StatusCode);
        Assert.Equal("application/pdf", descargaCliente.Content.Headers.ContentType?.MediaType);
        var bytesCliente = await descargaCliente.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(bytesCliente));
    }

    [Fact]
    public async Task FlujoComprador_3SeccionesConOpciones_PagoTarjetaYNumeroLlegadaSoloAdmin()
    {
        using var testScope = new SqliteTestScope();
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });

        // 1. Panadería: dos panes al ambiente con sabor y comentario
        var panHtml = await client.GetStringAsync("/Panaderia");
        var csrfPan = ExtraerVerificationToken(panHtml);
        await client.PostAsync("/Panaderia?handler=Agregar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "1",
            ["cantidad"] = "2",
            ["temperatura"] = "ambiente",
            ["sabor"] = "queso costeno",
            ["__RequestVerificationToken"] = csrfPan
        }));

        // 2. Bebidas: mediana con leche de soya, azúcar, vainilla y comentario
        var bebidaHtml = await client.GetStringAsync("/Bebidas");
        var csrfBebida = ExtraerVerificationToken(bebidaHtml);
        await client.PostAsync("/Bebidas?handler=Agregar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "10",
            ["cantidad"] = "1",
            ["tamano"] = "mediano",
            ["leche"] = "soya",
            ["azucar"] = "true",
            ["vainilla"] = "true",
            ["comentario"] = "sin canela",
            ["__RequestVerificationToken"] = csrfBebida
        }));

        // 3. Café-grano: bolsa de 500 g molida
        var granoHtml = await client.GetStringAsync("/CafeGrano");
        var csrfGrano = ExtraerVerificationToken(granoHtml);
        await client.PostAsync("/CafeGrano?handler=Agregar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "18",
            ["cantidad"] = "1",
            ["tamano"] = "500 g",
            ["molienda"] = "molido",
            ["__RequestVerificationToken"] = csrfGrano
        }));

        // 4. La Orden agrupa las tres secciones y muestra el total
        var ordenHtml = await client.GetStringAsync("/Orden");
        Assert.Contains("pandebono valluno especial", ordenHtml);
        Assert.Contains("cappuccino cremoso artesanal", ordenHtml);
        Assert.Contains("bolsa narino geisha altura", ordenHtml);
        Assert.Contains("Total a pagar", ordenHtml);

        // 5. Confirmar con tarjeta ficticia
        var csrfOrden = ExtraerVerificationToken(ordenHtml);
        var confirmar = await client.PostAsync("/Orden?handler=Confirmar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Checkout.NombreCliente"] = "Cliente de Prueba",
            ["Checkout.TelefonoContacto"] = "3009998877",
            ["Checkout.ModalidadEntrega"] = nameof(ModalidadEntrega.Domicilio),
            ["Checkout.MesaODireccion"] = "Calle 10 # 20-30",
            ["Checkout.MetodoPago"] = nameof(MetodoPago.Tarjeta),
            ["Checkout.TarjetaNumero"] = "4242 4242 4242 4242",
            ["Checkout.TarjetaTitular"] = "Cliente de Prueba",
            ["Checkout.TarjetaVencimiento"] = "12/30",
            ["Checkout.TarjetaCvv"] = "123",
            ["Checkout.PeticionEspecial"] = "alergico a las nueces",
            ["__RequestVerificationToken"] = csrfOrden
        }));
        var confirmacionHtml = await confirmar.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, confirmar.StatusCode);
        Assert.Contains("¡Gracias por tu compra!", confirmacionHtml);

        int pedidoId;
        int numeroLlegada;
        string codigo;
        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var pedido = await db.Pedidos
                .Include(p => p.Detalles)
                .OrderByDescending(p => p.Id)
                .FirstAsync();

            pedidoId = pedido.Id;
            numeroLlegada = pedido.NumeroLlegada;
            codigo = pedido.Codigo;

            Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
            Assert.True(pedido.PagoConfirmado);
            Assert.Equal("pago", pedido.EstadoPago);
            Assert.Equal(MetodoPago.Tarjeta, pedido.MetodoPago);
            Assert.Equal(9_600m, pedido.SubtotalPanaderiaCop);
            Assert.Equal(13_500m, pedido.SubtotalBebidasCop);
            Assert.Equal(46_000m, pedido.SubtotalCafeGranoCop);
            Assert.Equal(69_100m, pedido.SubtotalPanaderiaCop + pedido.SubtotalBebidasCop + pedido.SubtotalCafeGranoCop);
            Assert.Equal(5_528m, pedido.ImpuestoCop);
            Assert.Equal(74_628m, pedido.TotalCop);
            Assert.Equal(3, pedido.Detalles.Select(d => d.Seccion).Distinct().Count());
        }

        // 6. La confirmación del comprador no expone Id ni NumeroLlegada
        Assert.DoesNotContain("Llegada #", confirmacionHtml);
        Assert.DoesNotContain($"ID #{pedidoId}", confirmacionHtml);
        Assert.Contains(codigo, confirmacionHtml);

        // 7. El panel administrativo sí muestra ambos identificadores
        var adminHtml = await client.GetStringAsync($"/Admin/Pedidos?token={AdminToken}");
        Assert.Contains($"ID #{pedidoId} · Llegada #{numeroLlegada}", adminHtml);
        Assert.Contains("alergico a las nueces", adminHtml);
    }

    [Fact]
    public async Task TokenMiddleware_DistingueCredencialAdminDeClienteNormal()
    {
        using var testScope = new SqliteTestScope();
        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var pedido = await db.Pedidos.OrderBy(p => p.Id).FirstAsync();
            pedido.Estado = EstadoPedido.Pendiente;
            pedido.PeticionEspecial = "alergico a las nueces";
            await db.SaveChangesAsync();
        }

        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var sinToken = await client.GetAsync("/api/admin/ordenes-pendientes");
        Assert.Equal(HttpStatusCode.Unauthorized, sinToken.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ClienteToken);
        var prohibido = await client.GetAsync("/api/admin/ordenes-pendientes");
        Assert.Equal(HttpStatusCode.Forbidden, prohibido.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AdminToken);
        var permitido = await client.GetAsync("/api/admin/ordenes-pendientes");
        Assert.Equal(HttpStatusCode.OK, permitido.StatusCode);

        var json = await permitido.Content.ReadAsStringAsync();
        Assert.Contains("orden pendiente", json);
        Assert.Contains("alergico a las nueces", json);
    }
}
