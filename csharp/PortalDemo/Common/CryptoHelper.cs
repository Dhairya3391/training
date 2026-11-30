// crypto bits for the mysql demo, kept in one place so the demo stays readable
// Author: dhairya

using System.Security.Cryptography;
using System.Text;

namespace AppraisalPortal.PortalDemo.Common;

public static class CryptoHelper
{
    // hashing is one way, you cant get the password back from the hash.
    // we add a random salt per user so same passwords look different in db.
    // store it as salt and hash joined by a colon, verify by hashing again.
    public static string HashPassword(string password)
    {
        string salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(salt + password)));
        return salt + ":" + hash;
    }

    // check a login attempt against the stored value
    public static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;
        string again = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(parts[0] + password)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(again), Encoding.UTF8.GetBytes(parts[1]));
    }

    public static byte[] NewHmacKey()
    {
        return RandomNumberGenerator.GetBytes(32);
    }

    // hmac is a keyed hash, both sides need the same secret key.
    // if anyone edits the message the check fails, good for contribution data.
    public static string ComputeHmac(string message, byte[] key)
    {
        using var hmac = new HMACSHA256(key);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(message)));
    }

    // recompute and compare, false means tampered or wrong key
    public static bool VerifyHmac(string message, string tagHex, byte[] key)
    {
        string again = ComputeHmac(message, key);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(again), Encoding.UTF8.GetBytes(tagHex));
    }

    public static byte[] NewAesKey()
    {
        return RandomNumberGenerator.GetBytes(32);
    }

    // aes comes from the rijndael algorithm, same key encrypts and decrypts.
    // fast so it's fine for longer text like review comments.
    // we make a fresh random iv every time and stick it in front of the output.
    // iv is not secret, just never reuse the same iv with the same key.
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

    // split the iv back off and decrypt with the same key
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

    // rsa 2048 means a 2048-bit key pair, public key and private key.
    // public encrypts and verifies, private decrypts and signs.
    // its slow so only use it for tiny things like a token or a signature.
    // we use oaep with sha256 for encrypt, pkcs1 for signing.
    public static RSA CreateRsa2048()
    {
        return RSA.Create(2048);
    }

    public static string RsaEncrypt(string plainText, RSA publicKey)
    {
        byte[] cipher = publicKey.Encrypt(Encoding.UTF8.GetBytes(plainText), RSAEncryptionPadding.OaepSHA256);
        return Convert.ToBase64String(cipher);
    }

    public static string RsaDecrypt(string cipherB64, RSA privateKey)
    {
        byte[] cipher = Convert.FromBase64String(cipherB64);
        byte[] plain = privateKey.Decrypt(cipher, RSAEncryptionPadding.OaepSHA256);
        return Encoding.UTF8.GetString(plain);
    }

    // sign with private key, anyone with public key can check it
    public static string RsaSign(string message, RSA privateKey)
    {
        byte[] sig = privateKey.SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Convert.ToBase64String(sig);
    }

    public static bool RsaVerify(string message, string sigB64, RSA publicKey)
    {
        byte[] sig = Convert.FromBase64String(sigB64);
        return publicKey.VerifyData(Encoding.UTF8.GetBytes(message), sig, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }
}
