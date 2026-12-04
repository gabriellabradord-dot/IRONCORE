using System.Globalization;
using CafeC.Models;

namespace CafeC.Services;

/// <summary>
/// Opción elegible dentro de un formulario de personalización (tamaño, leche, sabor…).
/// </summary>
public sealed record OpcionProducto(string Clave, string Etiqueta, decimal RecargoCop);

/// <summary>
/// Reglas de personalización por sección de la cafetería virtual.
/// Todo el recargo se calcula en el servidor para que el comprador no pueda alterar precios.
/// </summary>
public static class OpcionesSeccion
{
    public static readonly IReadOnlyList<OpcionProducto> TamanosBebida = new[]
    {
        new OpcionProducto("pequeno", "Pequeño · 8 oz", 0m),
        new OpcionProducto("mediano", "Mediano · 12 oz", 1_500m),
        new OpcionProducto("grande", "Grande · 16 oz", 3_000m)
    };

    public static readonly IReadOnlyList<OpcionProducto> TiposLeche = new[]
    {
        new OpcionProducto("entera", "Leche entera", 0m),
        new OpcionProducto("descremada", "Leche descremada", 0m),
        new OpcionProducto("soya", "Leche de soya", 1_500m),
        new OpcionProducto("sin leche", "Sin leche", 0m)
    };

    public static readonly IReadOnlyList<OpcionProducto> TiposMolienda = new[]
    {
        new OpcionProducto("grano entero", "Grano entero", 0m),
        new OpcionProducto("molido", "Molido para tu método", 0m)
    };

    public static OpcionProducto Buscar(IReadOnlyList<OpcionProducto> opciones, string? clave) =>
        opciones.FirstOrDefault(o => string.Equals(o.Clave, clave, StringComparison.OrdinalIgnoreCase))
        ?? opciones[0];

    public static IReadOnlyList<OpcionProducto> TamanosGrano(Producto producto)
    {
        var baseCop = producto.PrecioCop;
        return new[]
        {
            new OpcionProducto("250 g", "Bolsa 250 g", Redondear(baseCop * 0.7m) - baseCop),
            new OpcionProducto("500 g", "Bolsa 500 g", 0m),
            new OpcionProducto("1 kg", "Bolsa 1 kg", Redondear(baseCop * 1.8m) - baseCop)
        };
    }

    public static decimal RecargoBebida(string? tamano, bool azucar, bool vainilla, string? leche)
    {
        var recargo = Buscar(TamanosBebida, tamano).RecargoCop;
        if (vainilla)
        {
            recargo += 1_000m;
        }
        recargo += Buscar(TiposLeche, leche).RecargoCop;
        return recargo;
    }

    public static string ConfiguracionBebida(string? tamano, bool azucar, bool vainilla, string? leche)
    {
        var tamanoElegido = Buscar(TamanosBebida, tamano);
        var lecheElegida = Buscar(TiposLeche, leche);
        var partes = new List<string>
        {
            $"tamano: {tamanoElegido.Etiqueta.ToLowerInvariant()}",
            $"leche: {lecheElegida.Etiqueta.ToLowerInvariant()}",
            azucar ? "azucar: si" : "azucar: no"
        };
        if (vainilla)
        {
            partes.Add("vainilla: si");
        }
        return string.Join(" | ", partes);
    }

    public static string ConfiguracionPan(Producto producto, string? temperatura, string? sabor)
    {
        var partes = new List<string>();
        if (producto.EsPan)
        {
            var temp = string.Equals(temperatura, "ambiente", StringComparison.OrdinalIgnoreCase)
                ? "ambiente"
                : "caliente";
            partes.Add($"temperatura: {temp}");
        }

        var saborLimpio = TextoNormalizador.NormalizarMinusculasSinEspeciales(sabor);
        if (!string.IsNullOrWhiteSpace(saborLimpio))
        {
            partes.Add($"sabor: {saborLimpio}");
        }
        return string.Join(" | ", partes);
    }

    public static decimal PrecioGrano(Producto producto, string? tamano)
    {
        var opcion = Buscar(TamanosGrano(producto), tamano);
        return Math.Max(500m, producto.PrecioCop + opcion.RecargoCop);
    }

    public static string ConfiguracionGrano(Producto producto, string? tamano, string? molienda)
    {
        var tamanoElegido = Buscar(TamanosGrano(producto), tamano);
        var moliendaElegida = Buscar(TiposMolienda, molienda);
        return $"bolsa: {tamanoElegido.Etiqueta.ToLowerInvariant()} | molienda: {moliendaElegida.Etiqueta.ToLowerInvariant()}";
    }

    public static string FormatearCop(decimal valor) =>
        string.Create(CultureInfo.GetCultureInfo("es-CO"), $"$ {valor:N0} COP");

    private static decimal Redondear(decimal valor) =>
        Math.Round(valor / 100m, MidpointRounding.AwayFromZero) * 100m;
}
