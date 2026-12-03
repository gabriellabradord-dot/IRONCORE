using System.ComponentModel.DataAnnotations;
using CafeC.Models;
using Xunit;

namespace CafeC.Tests;

public class MonedaYModelosTests
{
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
    [InlineData("Cafés de Origen", "cafes-de-origen")]
    [InlineData("Panadería Colombiana!", "panaderia-colombiana")]
    [InlineData("Café en Grano y Métodos", "cafe-en-grano-y-metodos")]
    public void GenerarSlug_NormalizaTildesYEspacios(string entrada, string esperado)
    {
        Assert.Equal(esperado, Categoria.GenerarSlug(entrada));
    }

    [Fact]
    public void Producto_ConPrecioFueraDeRango_FallaValidacion()
    {
        var producto = new Producto
        {
            Nombre = "Café Prueba",
            Descripcion = "Descripción suficientemente larga para pasar.",
            PrecioCop = 100m,
            Stock = 5,
            CategoriaId = 1
        };

        var resultados = new List<ValidationResult>();
        var valido = Validator.TryValidateObject(producto, new ValidationContext(producto), resultados, true);

        Assert.False(valido);
        Assert.Contains(resultados, r => r.MemberNames.Contains(nameof(Producto.PrecioCop)));
    }

    [Fact]
    public void Equipo_ConFechaFutura_FallaValidacion()
    {
        var equipo = new Equipo
        {
            Nombre = "Molino Test",
            Marca = "Mahlkönig",
            Estado = EstadoEquipo.Operativo,
            FechaAdquisicion = DateTime.Today.AddDays(3)
        };

        var resultados = new List<ValidationResult>();
        var valido = Validator.TryValidateObject(equipo, new ValidationContext(equipo), resultados, true);

        Assert.False(valido);
        Assert.Contains(resultados, r => r.MemberNames.Contains(nameof(Equipo.FechaAdquisicion)));
    }
}
