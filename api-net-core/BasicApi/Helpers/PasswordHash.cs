// Module: PasswordHash
// Purpose: hashes and verifies demo passwords.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using Microsoft.AspNetCore.Identity;

namespace BasicApi.Helpers;

/// <summary>Uses ASP.NET Core's salted, adaptive password hash format.</summary>
public static class PasswordHash
{
    private static readonly PasswordHasher<string> Hasher = new();

    public static string Hash(string username, string password) => Hasher.HashPassword(username, password);

    public static bool Verify(string username, string hash, string password) =>
        Hasher.VerifyHashedPassword(username, hash, password) != PasswordVerificationResult.Failed;
}
