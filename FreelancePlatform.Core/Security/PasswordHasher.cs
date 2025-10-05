using System;
using System.Security.Cryptography;

namespace FreelancePlatform.Core.Security;

public static class PasswordHasher
{
    public static (string Salt, string Hash) HashPassword(string password, int iterations = 100_000)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, iterations, HashAlgorithmName.SHA256);
        byte[] hashBytes = pbkdf2.GetBytes(32);
        return (Convert.ToBase64String(saltBytes), Convert.ToBase64String(hashBytes));
    }

    public static bool Verify(string password, string saltBase64, string expectedHashBase64, int iterations = 100_000)
    {
        byte[] saltBytes = Convert.FromBase64String(saltBase64);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, iterations, HashAlgorithmName.SHA256);
        byte[] hashBytes = pbkdf2.GetBytes(32);
        return CryptographicOperations.FixedTimeEquals(hashBytes, Convert.FromBase64String(expectedHashBase64));
    }
}
