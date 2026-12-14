// Module: demo password hashing
// Purpose: keep the password column out of the API and out of logs.
// Description: lower-case hex SHA-256, compared in constant time. The demo
//   users all share "pass123"; the seed writes the hash, never the plain text.
// Original Author: dhairya

using System.Security.Cryptography;
using System.Text;

namespace BasicApi.Helpers;

/// <summary>SHA-256 helper for the demo user table.</summary>
public static class PasswordHash
{
    #region Public Methods

    /// <summary>Returns the lower-case hex SHA-256 of a password.</summary>
    public static string Compute(string password) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).ToLowerInvariant();

    /// <summary>Compares a password with a stored hash without leaking timing.</summary>
    public static bool Matches(string password, string hash) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Compute(password)),
            Encoding.UTF8.GetBytes(hash));

    #endregion
}

// shortcut: SHA-256 without a salt is demo-only; use PBKDF2/Argon2 or
// ASP.NET Core Identity's PasswordHasher when real accounts are stored.
