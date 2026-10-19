using System.Security.Cryptography;
using System.Text;

// Module: security demo
// Purpose: hash a password with salt instead of storing plain text
// Description: salted SHA256 hash and compare, same idea as login password column
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the security demo and prints the result.
/// Real-life use: never store appUser passwords as plain text —
/// store salt + hash and compare hashes at login.
/// </summary>
public static class SecurityDemo
{
    #region Public Methods

    /// <summary>
    /// Hashes a password and verifies it once correctly
    /// and once wrongly. Called once from Program.cs.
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
    /// Hashes password + salt with SHA256.
    /// </summary>
    public static string Hash(string password, string salt) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + password)));

    /// <summary>
    /// Checks a password against stored salt + hash.
    /// </summary>
    public static bool Verify(string password, string salt, string hash) => Hash(password, salt) == hash;

    #endregion
}
