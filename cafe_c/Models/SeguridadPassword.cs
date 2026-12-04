using System.Security.Cryptography;

namespace CafeC.Models;

/// <summary>
/// Hash y verificación segura de contraseñas usando PBKDF2-SHA256 con salt aleatorio
/// y comparación en tiempo constante.
/// </summary>
public static class SeguridadPassword
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;
    private const string Prefix = "pbkdf2$sha256";

    public static string Hashear(string passwordPlano)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordPlano);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            passwordPlano,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);

        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string passwordPlano, string hashAlmacenado)
    {
        if (string.IsNullOrEmpty(passwordPlano) || string.IsNullOrWhiteSpace(hashAlmacenado))
        {
            return false;
        }

        if (!hashAlmacenado.StartsWith(Prefix + "$", StringComparison.Ordinal))
        {
            return false;
        }

        var partes = hashAlmacenado.Split('$');
        if (partes.Length != 5 || !int.TryParse(partes[2], out var iteraciones))
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(partes[3]);
            var esperado = Convert.FromBase64String(partes[4]);
            var calculado = Rfc2898DeriveBytes.Pbkdf2(
                passwordPlano,
                salt,
                iteraciones,
                HashAlgorithmName.SHA256,
                esperado.Length);

            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch
        {
            return false;
        }
    }
}
