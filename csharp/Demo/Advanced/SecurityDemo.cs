// Module: security demo
// Purpose: hash a password with salt instead of storing plain text
// Description: salted SHA256 hash and compare, same idea as the login
//   password column.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Password handling the way login should: random salt + SHA256, compare
/// hashes instead of plain text. Short demo, deliberately terse.
/// </summary>
public static class SecurityDemo
{
    #region Public Methods

    /// <summary>
    /// Hashes once, verifies correctly and wrongly. Called from Program.cs.
    /// Process: random 16-byte salt, hash 'secret123', print a prefix,
    /// then show Verify true for the right password and false otherwise.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Security");

        var salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        var hash = Hash("secret123", salt);
        Console.WriteLine($"hash: {hash[..16]}...");
        Console.WriteLine($"correct password: {Verify("secret123", salt, hash)}");
        Console.WriteLine($"wrong password: {Verify("nope", salt, hash)}");

        Console.WriteLine();
    }

    /// <summary>
    /// SHA256 over salt + password, hex-encoded. Called from Run and Verify.
    /// Process: UTF8 bytes of (salt + password), one SHA256 pass.
    /// </summary>
    /// <param name="password">string plain text, e.g. 'secret123'.</param>
    /// <param name="salt">string hex salt, e.g. 32 hex chars from 16 random
    /// bytes.</param>
    /// <returns>string uppercase hex SHA256 digest (64 chars).</returns>
    public static string Hash(string password, string salt) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + password)));

    /// <summary>
    /// Re-hashes and compares. Called from Run.
    /// Process: Hash(password, salt) then constant-shape equality check.
    /// </summary>
    /// <param name="password">string attempt to test, e.g. 'secret123' or
    /// 'nope'.</param>
    /// <param name="salt">string stored hex salt for this user.</param>
    /// <param name="hash">string stored hex digest to match.</param>
    /// <returns>bool true when the attempt hashes to the stored value.</returns>
    public static bool Verify(string password, string salt, string hash) => Hash(password, salt) == hash;

    #endregion
}
