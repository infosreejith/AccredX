using System.Security.Cryptography;
using System.Text;

namespace AccredX.WebApi.Common;

/// <summary>
/// PBKDF2-SHA256 password hashing.
/// Format: base64(salt).base64(hash)
/// Drop-in replacement path to bcrypt if desired later — just swap Hash/Verify.
/// </summary>
public static class PasswordHelper
{
    const int SaltSize       = 16;   // 128 bits
    const int HashSize       = 32;   // 256 bits
    const int Iterations     = 100_000;

    /// <summary>Returns a salted PBKDF2 hash suitable for storage.</summary>
    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    /// <summary>Constant-time comparison against a stored hash.</summary>
    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 2) return false;

        byte[] salt, expected;
        try
        {
            salt     = Convert.FromBase64String(parts[0]);
            expected = Convert.FromBase64String(parts[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
