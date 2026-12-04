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
    private const string AdminToken = "tok_admin_cafecore_2026";
    private const string ClienteToken = "tok_cliente_camila_2026";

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
    public async Task PeticionConToken_ValidaAdminParaOrdenesPendientesGastosYStockCafeEnMinusculas()
    {
        using var testScope = new SqliteTestScope();
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // 1. Sin token -> 401
        var sinToken = await client.GetAsync("/api/admin/ordenes-pendientes");
        Assert.Equal(HttpStatusCode.Unauthorized, sinToken.StatusCode);

        // 2. Con token de cliente -> 403 Forbidden
        using var reqCliente = new HttpRequestMessage(HttpMethod.Get, "/api/admin/gastos-mensuales");
        reqCliente.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ClienteToken);
        var conTokenCliente = await client.SendAsync(reqCliente);
        Assert.Equal(HttpStatusCode.Forbidden, conTokenCliente.StatusCode);

        // 3. Con token de Admin -> 200 OK en pedidos pendientes, gastos mensuales y stock de marcas de café
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AdminToken);

        var pendientesResp = await client.GetAsync("/api/admin/ordenes-pendientes");
        var pendientesJson = await pendientesResp.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, pendientesResp.StatusCode);
        Assert.Contains("orden pendiente", pendientesJson);
        Assert.Contains("alergico a las nueces", pendientesJson);

        var gastosResp = await client.GetAsync("/api/admin/gastos-mensuales");
        Assert.Equal(HttpStatusCode.OK, gastosResp.StatusCode);

        var stockResp = await client.GetAsync("/api/admin/stock-cafe");
        var stockJson = await stockResp.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, stockResp.StatusCode);
        Assert.Contains("juan valdez", stockJson);

        // 4. Verificar en SQLite que todas las marcas, items y los 10 deliveries cumplen las reglas
        using var scope = testScope.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();

        var marcas = await db.StockMarcasCafe.ToListAsync();
        Assert.Equal(10, marcas.Count);
        Assert.All(marcas, m => Assert.True(TextoNormalizador.EsValido(m.Marca)));

        var productos = await db.Productos.ToListAsync();
        Assert.All(productos, p => Assert.True(TextoNormalizador.EsValido(p.Nombre)));

        var deliveries = await db.Repartidores.CountAsync();
        Assert.Equal(10, deliveries);
    }

    [Fact]
    public async Task FlujoCompleto_OrdenPendiente_Confirmar_AsignarDeliveryPdf_AnexarComprobanteYEnviar()
    {
        using var testScope = new SqliteTestScope();
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });

        // 1. Cliente crea pedido contra-entrega con petición especial "alergico a las nueces"
        var tiendaHtml = await client.GetStringAsync("/Tienda");
        var tokenTienda = ExtraerVerificationToken(tiendaHtml);

        await client.PostAsync("/Tienda?handler=AgregarCarrito", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["productoId"] = "1",
            ["cantidad"] = "2",
            ["__RequestVerificationToken"] = tokenTienda
        }));

        var carritoHtml = await client.GetStringAsync("/Carrito");
        var tokenCarrito = ExtraerVerificationToken(carritoHtml);

        var crearOrdenResp = await client.PostAsync("/Carrito?handler=Confirmar", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Checkout.NombreCliente"] = "Laura Martínez",
            ["Checkout.TelefonoContacto"] = "3001234567",
            ["Checkout.ModalidadEntrega"] = nameof(ModalidadEntrega.Domicilio),
            ["Checkout.MesaODireccion"] = "Calle 85 # 14-20 Apto 501",
            ["Checkout.MetodoPago"] = nameof(MetodoPago.Efectivo),
            ["Checkout.PagoConfirmado"] = "false",
            ["Checkout.PeticionEspecial"] = "alergico a las nueces",
            ["__RequestVerificationToken"] = tokenCarrito
        }));
        Assert.Equal(HttpStatusCode.OK, crearOrdenResp.StatusCode);

        int pedidoId;
        string codigoOrden;
        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var recienCreado = await db.Pedidos.OrderByDescending(p => p.Id).FirstAsync();
            pedidoId = recienCreado.Id;
            codigoOrden = recienCreado.Codigo;
            Assert.Equal(EstadoPedido.Pendiente, recienCreado.Estado);
        }

        // 2. Admin entra con su Token (?token=tok_admin_cafecore_2026) al Centro de Órdenes
        var adminHtml1 = await client.GetStringAsync($"/Admin/Pedidos?token={AdminToken}");
        Assert.Contains(codigoOrden, adminHtml1);
        Assert.Contains("alergico a las nueces", adminHtml1);
        var csrf1 = ExtraerVerificationToken(adminHtml1);

        // 3. Etapa 1 -> Etapa 2: Confirmar orden pendiente -> pasa a "Próximos a entrega"
        var confirmarResp = await client.PostAsync("/Admin/Pedidos?handler=ConfirmarOrden", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["pedidoId"] = pedidoId.ToString(),
            ["pagoConfirmado"] = "false",
            ["peticionEspecial"] = "alergico a las nueces sin trazas",
            ["__RequestVerificationToken"] = csrf1
        }));
        var adminHtml2 = await confirmarResp.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, confirmarResp.StatusCode);
        Assert.Contains("Próximos a entrega", adminHtml2);

        // 4. Etapa 2 -> Etapa 3: Asignar delivery #4 (DEL-04, Tlf 3207452164) -> genera PDF contra-entrega
        var csrf2 = ExtraerVerificationToken(adminHtml2);
        var asignarResp = await client.PostAsync("/Admin/Pedidos?handler=AsignarDelivery", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["pedidoId"] = pedidoId.ToString(),
            ["repartidorId"] = "4",
            ["__RequestVerificationToken"] = csrf2
        }));
        var adminHtml3 = await asignarResp.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, asignarResp.StatusCode);
        Assert.Contains("DEL-04", adminHtml3);

        // Descargar el comprobante PDF generado y verificar contenido contra-entrega
        var pdfBytes = await client.GetByteArrayAsync($"/Admin/Pedidos?handler=DescargarPdf&pedidoId={pedidoId}");
        var pdfTexto = Encoding.Latin1.GetString(pdfBytes);
        Assert.StartsWith("%PDF-1.4", pdfTexto);
        Assert.Contains("PAGO CONTRA-ENTREGA , PENDIENTE $ 9.600 COP", pdfTexto);
        Assert.Contains("3207452164", pdfTexto);

        // 5. Etapa 3 -> Final: En "Órdenes a entregar", anexar el comprobante PDF y enviar pedido
        var csrf3 = ExtraerVerificationToken(adminHtml3);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new StringContent(pedidoId.ToString()), "pedidoId");
        multipart.Add(new StringContent(csrf3), "__RequestVerificationToken");

        var pdfContent = new ByteArrayContent(pdfBytes);
        pdfContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        multipart.Add(pdfContent, "archivoComprobante", $"comprobante-{codigoOrden}.pdf");

        var enviarResp = await client.PostAsync("/Admin/Pedidos?handler=AnexarYEnviar", multipart);
        var adminHtmlFinal = await enviarResp.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, enviarResp.StatusCode);
        Assert.Contains("¡Pedido enviado!", adminHtmlFinal);

        using (var scope = testScope.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            var despachado = await db.Pedidos.FindAsync(pedidoId);
            Assert.Equal(EstadoPedido.Enviado, despachado!.Estado);
            Assert.False(string.IsNullOrWhiteSpace(despachado.ComprobanteAnexadoRuta));
        }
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

        // Panadería: pan con temperatura y sabor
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

        // Bebidas: tamaño mediano, leche de soya, azúcar y vainilla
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

        // Café-grano: bolsa de 500 g molida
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

        // La Orden muestra las 3 secciones y sus subtotales
        var ordenHtml = await client.GetStringAsync("/Orden");
        Assert.Contains("pandebono valluno especial", ordenHtml);
        Assert.Contains("cappuccino cremoso artesanal", ordenHtml);
        Assert.Contains("bolsa narino geisha altura", ordenHtml);
        Assert.Contains("Total a pagar", ordenHtml);

        // Confirmar con tarjeta ficticia => en base de datos queda como pago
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
            Assert.True(pedido.SubtotalPanaderiaCop > 0);
            Assert.True(pedido.SubtotalBebidasCop > 0);
            Assert.True(pedido.SubtotalCafeGranoCop > 0);
            Assert.True(pedido.ImpuestoCop > 0);
            Assert.Equal(3, pedido.Detalles.Select(d => d.Seccion).Distinct().Count());
        }

        // El comprador nunca ve Id ni NumeroLlegada en la confirmación
        Assert.DoesNotContain("Llegada #", confirmacionHtml);
        Assert.DoesNotContain($"ID #{pedidoId}", confirmacionHtml);
        Assert.Contains(codigo, confirmacionHtml);

        // El administrador sí ve Id y NumeroLlegada en su panel
        var adminHtml = await client.GetStringAsync($"/Admin/Pedidos?token={AdminToken}");
        Assert.Contains($"ID #{pedidoId} · Llegada #{numeroLlegada}", adminHtml);
        Assert.Contains("alergico a las nueces", adminHtml);
    }

    [Fact]
    public async Task AdminStockYGastos_NormalizaMarcasAMinusculasSinEspeciales()
    {
        using var testScope = new SqliteTestScope();
        using var client = testScope.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = true
        });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AdminToken);

        var stockHtml = await client.GetStringAsync("/Admin/StockCafe");
        var csrf = ExtraerVerificationToken(stockHtml);

        var resp = await client.PostAsync("/Admin/StockCafe?handler=AgregarMarca", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["NuevaMarca.Marca"] = "Café Águila Roja! #1",
            ["NuevaMarca.Origen"] = "Valle del Cauca!",
            ["NuevaMarca.TipoTostion"] = "oscura",
            ["NuevaMarca.StockKilos"] = "20",
            ["NuevaMarca.BolsasDisponibles"] = "40",
            ["NuevaMarca.CostoKiloCop"] = "45000",
            ["__RequestVerificationToken"] = csrf
        }));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var stockActualizadoHtml = await client.GetStringAsync("/Admin/StockCafe");
        Assert.Contains("cafe aguila roja 1", stockActualizadoHtml);
        Assert.Contains("valle del cauca", stockActualizadoHtml);

        var gastosResp = await client.GetAsync("/Admin/Gastos");
        Assert.Equal(HttpStatusCode.OK, gastosResp.StatusCode);
    }
}
