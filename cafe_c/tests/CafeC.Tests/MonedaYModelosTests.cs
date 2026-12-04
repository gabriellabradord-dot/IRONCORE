using System.ComponentModel.DataAnnotations;
using System.Text;
using CafeC.Models;
using CafeC.Services;
using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace CafeC.Tests;

public class MonedaYModelosTests
{
    private sealed class FakeEnv : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "CafeC";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Development";
        public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = Path.GetTempPath();
    }

    [Theory]
    [InlineData(4800, "$ 4.800 COP")]
    [InlineData(9500, "$ 9.500 COP")]
    [InlineData(38000, "$ 38.000 COP")]
    [InlineData(1250000, "$ 1.250.000 COP")]
    public void ToCop_FormateaConSeparadorDeMilesColombiano(decimal valor, string esperado)
    {
        Assert.Equal(esperado, valor.ToCop());
    }

    [Theory]
    [InlineData("Café Quindío Especial!", "cafe quindio especial")]
    [InlineData("JUAN VALDEZ - Origen_Huila", "juan valdez origen huila")]
    [InlineData("Pandebono Valluno & Queso", "pandebono valluno queso")]
    public void TextoNormalizador_ConvierteAMinusculasSinCaracteresEspeciales(string entrada, string esperado)
    {
        var normalizado = TextoNormalizador.NormalizarMinusculasSinEspeciales(entrada);
        Assert.Equal(esperado, normalizado);
        Assert.True(TextoNormalizador.EsValido(normalizado));
    }

    [Fact]
    public void ComprobantePdf_OrdenPaga_IncluyeOrdenDireccionTlfYGraciasPorSuCompra()
    {
        var pdfService = new ComprobantePdfService(new FakeEnv());
        var pedido = new Pedido
        {
            Codigo = "CF-20261203-7777",
            NombreCliente = "Camila Andrea Gómez",
            MesaODireccion = "Cra 15 # 85-20 Apto 402",
            PagoConfirmado = true,
            TotalCop = 19100m,
            PeticionEspecial = "alergico a las nueces",
            Detalles = new List<DetallePedido>
            {
                new() { NombreProducto = "cappuccino artesanal", Cantidad = 1, PrecioUnitarioCop = 9500m },
                new() { NombreProducto = "pandebono valluno recien horneado", Cantidad = 2, PrecioUnitarioCop = 4800m }
            }
        };
        var repartidor = new Repartidor
        {
            Id = 1,
            Codigo = "DEL-01",
            Nombre = "Sebastián Morales",
            Telefono = "3004128891",
            Vehiculo = "Moto Yamaha FZ 150"
        };

        var bytes = pdfService.GenerarPdfBytes(pedido, repartidor);
        var textoPdf = Encoding.Latin1.GetString(bytes);

        Assert.StartsWith("%PDF-1.4", textoPdf);
        Assert.Contains("CF-20261203-7777", textoPdf);
        Assert.Contains("Cra 15 # 85-20 Apto 402", textoPdf);
        Assert.Contains("3004128891", textoPdf);
        Assert.Contains("GRACIAS POR SU COMPRA", textoPdf);
        Assert.DoesNotContain("PAGO CONTRA-ENTREGA", textoPdf);
    }

    [Fact]
    public void ComprobantePdf_OrdenNoPaga_IndicaPagoContraEntregaYPendienteCop()
    {
        var pdfService = new ComprobantePdfService(new FakeEnv());
        var pedido = new Pedido
        {
            Codigo = "CF-20261203-8888",
            NombreCliente = "Mateo Restrepo",
            MesaODireccion = "Calle 72 # 10-34 Oficina 305",
            PagoConfirmado = false,
            TotalCop = 50000m,
            PeticionEspecial = "sin azucar",
            Detalles = new List<DetallePedido>
            {
                new() { NombreProducto = "cafe especial huila 340 g", Cantidad = 1, PrecioUnitarioCop = 38000m },
                new() { NombreProducto = "cold brew naranja panela", Cantidad = 1, PrecioUnitarioCop = 12000m }
            }
        };
        var repartidor = new Repartidor
        {
            Id = 2,
            Codigo = "DEL-02",
            Nombre = "Valentina Castaño",
            Telefono = "3105239942",
            Vehiculo = "Scooter Eléctrica"
        };

        var bytes = pdfService.GenerarPdfBytes(pedido, repartidor);
        var textoPdf = Encoding.Latin1.GetString(bytes);

        Assert.StartsWith("%PDF-1.4", textoPdf);
        Assert.Contains("PAGO CONTRA-ENTREGA , PENDIENTE $ 50.000 COP", textoPdf);
        Assert.Contains("3105239942", textoPdf);
        Assert.DoesNotContain("GRACIAS POR SU COMPRA", textoPdf);
    }
}
