using System.Security.Cryptography;
using System.Text;
using Roc.Admin.Application.IServices;

namespace Roc.Admin.Application.Services;

public class PasswordHasherService : IPasswordHasherService {
    public string Hash(string password) {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = HashPassword(password, salt);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    public bool Verify(string hash, string password) {
        var parts = hash.Split(':', 2);
        if (parts.Length != 2) {
            return false;
        }
        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        var actual = HashPassword(password, salt);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] HashPassword(string password, byte[] salt) {
        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32
        );
    }
}
