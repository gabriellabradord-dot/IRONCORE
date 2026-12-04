using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CafeC.Models;

/// <summary>
/// Normaliza y valida textos que por regla de negocio deben ir estrictamente
/// en minúsculas y sin caracteres especiales ni tildes (solo a-z, 0-9 y espacios).
/// </summary>
public static partial class TextoNormalizador
{
    [GeneratedRegex(@"^[a-z0-9]+( [a-z0-9]+)*$")]
    private static partial Regex PatronValidoRegex();

    public static string NormalizarMinusculasSinEspeciales(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        var descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(descompuesto.Length);
        var espacioPendiente = false;

        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
            {
                if (espacioPendiente && sb.Length > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(c);
                espacioPendiente = false;
            }
            else
            {
                espacioPendiente = true;
            }
        }

        return sb.ToString();
    }

    public static bool EsValido(string? texto)
    {
        return !string.IsNullOrWhiteSpace(texto) && PatronValidoRegex().IsMatch(texto);
    }
}

/// <summary>
/// Valida que el campo contenga únicamente minúsculas (a-z), números (0-9) y espacios simples.
/// </summary>
public sealed class MinusculasSinEspecialesAttribute : ValidationAttribute
{
    public MinusculasSinEspecialesAttribute()
    {
        ErrorMessage = "Debe escribirse en minúsculas y sin tildes ni caracteres especiales (solo letras a-z, números y espacios).";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is string texto && TextoNormalizador.EsValido(texto))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage, validationContext.MemberName is not null
            ? new[] { validationContext.MemberName }
            : null);
    }
}
