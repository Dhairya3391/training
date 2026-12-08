using System;
using System.Security.Cryptography;
using System.Text;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Salted SHA256 password hashing for the demo users. Never store plain text:
    /// store "salt:hash" and compare with a fixed-time comparison. Uses the .NET
    /// Framework-compatible crypto APIs (no SHA256.HashData / Convert.ToHexString).
    /// </summary>
    public static class PasswordHasher
    {
        public static string Create(string password)
        {
            var saltBytes = new byte[16];
            using (var generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(saltBytes);
            }

            var salt = Hex.ToHex(saltBytes);
            return salt + ":" + Hash(password, salt);
        }

        public static bool Verify(string password, string stored)
        {
            var parts = stored.Split(new[] { ':' }, 2);
            if (parts.Length != 2)
            {
                return false;
            }

            var actual = Encoding.ASCII.GetBytes(Hash(password, parts[0]));
            var expected = Encoding.ASCII.GetBytes(parts[1]);
            if (actual.Length != expected.Length)
            {
                return false;
            }

            var difference = 0;
            for (var i = 0; i < actual.Length; i++)
            {
                difference |= actual[i] ^ expected[i];
            }
            return difference == 0;
        }

        private static string Hash(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                return Hex.ToHex(sha.ComputeHash(Encoding.UTF8.GetBytes(salt + password)));
            }
        }

    }
}
