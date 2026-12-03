using System.Globalization;

namespace CafeC.Models;

/// <summary>
/// Utilidades de formato para precios en pesos colombianos (COP).
/// </summary>
public static class MonedaExtensions
{
    private static readonly NumberFormatInfo CopNumberFormat = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ",",
        NumberDecimalDigits = 0
    };

    public static string ToCop(this decimal valor)
        => $"$ {Math.Round(valor, 0, MidpointRounding.AwayFromZero).ToString("N0", CopNumberFormat)} COP";

    public static string ToCop(this int valor)
        => ((decimal)valor).ToCop();
}
