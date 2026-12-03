using System.Security.Cryptography;
using System.Text;

namespace AppraisalPortal.Api;

/// <summary>
/// Salted SHA256 password hashing for the demo users. Never store plain text:
/// store "salt:hash" and compare with a fixed-time comparison.
/// </summary>
public static class PasswordHasher
{
    public static string Create(string password)
    {
        var salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        return $"{salt}:{Hash(password, salt)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split(':', 2);
        if (parts.Length != 2)
        {
            return false;
        }

        var actual = Encoding.ASCII.GetBytes(Hash(password, parts[0]));
        var expected = Encoding.ASCII.GetBytes(parts[1]);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static string Hash(string password, string salt)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
