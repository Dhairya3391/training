// Module: Common / CryptoHelper
// Purpose: All crypto for MySqlContextDemo in one static helper.
// Description: Salted SHA256 for passwords, HMAC-SHA256 for tamper tags,
//   AES-256 (Rijndael lineage) for private review text, RSA-2048 for tiny
//   tokens + signatures. I keep keys as byte[]/RSA objects and hashes as
//   hex or Base64 strings so DB columns stay plain VARCHAR/TEXT.
// Original Author: dhairya

using System.Security.Cryptography;
using System.Text;

namespace AppraisalPortal.PortalDemo.Common;

/// <summary>
/// Hashing, HMAC, AES and RSA one-liners. Overall tasks: hide algorithm
/// choices from demos so MySqlContextDemo reads as intent, not plumbing.
/// </summary>
public static class CryptoHelper
{
    #region Public Methods

    /// <summary>
    /// Tasks: salt + SHA256 a password for storage.
    /// Called From: MySqlContextDemo user insert.
    /// Process logic: 16 random salt bytes (hex) + SHA256(salt+password);
    /// stored as "salt:hash". The salt makes identical passwords differ.
    /// Example: HashPassword("secret123") = "A3F9...:C41D...".
    /// </summary>
    /// <param name="password">Data type string, plain attempt. Example: "secret123".</param>
    /// <returns>Salt:hash hex pair to store in passwordHash.</returns>
    public static string HashPassword(string password)
    {
        string salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + password)));
        return salt + ":" + hash;
    }

    /// <summary>
    /// Tasks: check a login attempt without ever decrypting.
    /// Called From: login verification prints in the demo.
    /// Process logic: split salt, re-hash attempt, fixed-time compare
    /// so timing leaks nothing. Returns false on malformed stored too.
    /// </summary>
    /// <param name="password">Data type string, attempt. Example: "secret123".</param>
    /// <param name="stored">Data type string, salt:hash. Example: output of HashPassword.</param>
    /// <returns>True on match. Example: true for right password, false for "nope".</returns>
    public static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;
        string again = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(parts[0] + password)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(again), Encoding.UTF8.GetBytes(parts[1]));
    }

    /// <summary>
    /// Tasks: mint a 256-bit HMAC key.
    /// Called From: demo HMAC section.
    /// </summary>
    /// <returns>32 random bytes. Example: NewHmacKey().Length == 32.</returns>
    public static byte[] NewHmacKey()
    {
        return RandomNumberGenerator.GetBytes(32);
    }

    /// <summary>
    /// Tasks: tag a message so edits are detectable (both sides share key).
    /// Called From: contribution payload demo.
    /// Process logic: HMAC-SHA256 over UTF8 bytes, hex out.
    /// Example: ComputeHmac("ajay did 4.5 hours...", key) = "9BE2...".
    /// </summary>
    /// <param name="message">Data type string. Example: "ajay did 4.5 hours dev in period 1".</param>
    /// <param name="key">Data type byte[], 32 bytes. Example: NewHmacKey().</param>
    /// <returns>Hex tag to store alongside the message.</returns>
    public static string ComputeHmac(string message, byte[] key)
    {
        using var hmac = new HMACSHA256(key);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(message)));
    }

    /// <summary>
    /// Tasks: recompute + compare a tag; false means tampered/wrong key.
    /// Called From: demo prints for original vs edited message.
    /// </summary>
    /// <param name="message">Data type string, as received. Example: payload + " edited".</param>
    /// <param name="tagHex">Data type string, expected tag. Example: ComputeHmac output.</param>
    /// <param name="key">Data type byte[], shared secret.</param>
    /// <returns>True when intact. Example: false for the edited copy.</returns>
    public static bool VerifyHmac(string message, string tagHex, byte[] key)
    {
        string again = ComputeHmac(message, key);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(again), Encoding.UTF8.GetBytes(tagHex));
    }

    /// <summary>
    /// Tasks: mint a 256-bit AES key.
    /// Called From: private-note demo.
    /// </summary>
    /// <returns>32 random bytes for AES-256.</returns>
    public static byte[] NewAesKey()
    {
        return RandomNumberGenerator.GetBytes(32);
    }

    /// <summary>
    /// Tasks: AES-encrypt longer text like review comments.
    /// Called From: secret review insert.
    /// Process logic: AES descends from Rijndael; same key both ways.
    /// Fresh random IV per call, prepended to output (IV is not secret,
    /// just never reused with the same key). Payload is Base64(iv+cipher).
    /// Example: AesEncrypt("keep this private", key) = "QmFzZTY0...".
    /// </summary>
    /// <param name="plainText">Data type string. Example: "needs help with joins".</param>
    /// <param name="key">Data type byte[], 32 bytes (AES-256).</param>
    /// <returns>Base64 blob safe for a TEXT column.</returns>
    public static string AesEncrypt(string plainText, byte[] key)
    {
        using var aes = Aes.Create();
        aes.Key = key;
        aes.GenerateIV();
        using var enc = aes.CreateEncryptor();
        byte[] plain = Encoding.UTF8.GetBytes(plainText);
        byte[] cipher = enc.TransformFinalBlock(plain, 0, plain.Length);
        byte[] joined = new byte[aes.IV.Length + cipher.Length];
        Buffer.BlockCopy(aes.IV, 0, joined, 0, aes.IV.Length);
        Buffer.BlockCopy(cipher, 0, joined, aes.IV.Length, cipher.Length);
        return Convert.ToBase64String(joined);
    }

    /// <summary>
    /// Tasks: reverse AesEncrypt with the same key.
    /// Called From: reading the secret review back.
    /// Process logic: split first 16 bytes as IV, decrypt the rest.
    /// </summary>
    /// <param name="payloadB64">Data type string, AesEncrypt output. Example: "QmFzZTY0...".</param>
    /// <param name="key">Data type byte[], same 32 bytes.</param>
    /// <returns>Original plain text.</returns>
    public static string AesDecrypt(string payloadB64, byte[] key)
    {
        byte[] all = Convert.FromBase64String(payloadB64);
        using var aes = Aes.Create();
        aes.Key = key;
        byte[] iv = new byte[16];
        byte[] cipher = new byte[all.Length - 16];
        Buffer.BlockCopy(all, 0, iv, 0, 16);
        Buffer.BlockCopy(all, 16, cipher, 0, cipher.Length);
        aes.IV = iv;
        using var dec = aes.CreateDecryptor();
        byte[] plain = dec.TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plain);
    }

    /// <summary>
    /// Tasks: create a throwaway 2048-bit RSA pair for the demo.
    /// Called From: token + signature section (using block).
    /// Why 2048: public locks/verifies, private opens/signs; bigger is
    /// slower and this is only for tiny payloads anyway.
    /// </summary>
    /// <returns>RSA with both keys; dispose after use.</returns>
    public static RSA CreateRsa2048()
    {
        return RSA.Create(2048);
    }

    /// <summary>
    /// Tasks: lock a tiny string with the public half (OAEP-SHA256).
    /// Called From: "bonus ajay q1" token demo.
    /// </summary>
    /// <param name="plainText">Data type string, short. Example: "bonus ajay q1".</param>
    /// <param name="publicKey">Data type RSA (holds public part).</param>
    /// <returns>Base64 cipher.</returns>
    public static string RsaEncrypt(string plainText, RSA publicKey)
    {
        byte[] cipher = publicKey.Encrypt(Encoding.UTF8.GetBytes(plainText), RSAEncryptionPadding.OaepSHA256);
        return Convert.ToBase64String(cipher);
    }

    /// <summary>
    /// Tasks: open an RSA cipher with the private half.
    /// </summary>
    /// <param name="cipherB64">Data type string, RsaEncrypt output.</param>
    /// <param name="privateKey">Data type RSA (holds private part).</param>
    /// <returns>Original text. Example: "bonus ajay q1".</returns>
    public static string RsaDecrypt(string cipherB64, RSA privateKey)
    {
        byte[] cipher = Convert.FromBase64String(cipherB64);
        byte[] plain = privateKey.Decrypt(cipher, RSAEncryptionPadding.OaepSHA256);
        return Encoding.UTF8.GetString(plain);
    }

    /// <summary>
    /// Tasks: sign a message with the private key (PKCS1 + SHA256).
    /// Called From: "q1 locked by dhairya" demo.
    /// </summary>
    /// <param name="message">Data type string. Example: "q1 locked by dhairya".</param>
    /// <param name="privateKey">Data type RSA.</param>
    /// <returns>Base64 signature.</returns>
    public static string RsaSign(string message, RSA privateKey)
    {
        byte[] sig = privateKey.SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Convert.ToBase64String(sig);
    }

    /// <summary>
    /// Tasks: check a signature with the public half; false on edits.
    /// </summary>
    /// <param name="message">Data type string, as received.</param>
    /// <param name="sigB64">Data type string, RsaSign output.</param>
    /// <param name="publicKey">Data type RSA.</param>
    /// <returns>True when untouched. Example: false for report + " edited".</returns>
    public static bool RsaVerify(string message, string sigB64, RSA publicKey)
    {
        byte[] sig = Convert.FromBase64String(sigB64);
        return publicKey.VerifyData(Encoding.UTF8.GetBytes(message), sig, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    #endregion
}
