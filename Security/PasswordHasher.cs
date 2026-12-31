using System.Security.Cryptography;
using System.Text;

namespace API_AIDI.Security;

/// <summary>
/// Triển khai băm mật khẩu bảo mật chuẩn bằng thuật toán PBKDF2 (HMAC-SHA256, 100,000 vòng lặp).
/// Ngăn chặn tấn công Brute-force, Rainbow table và Timing attack.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16; // 128-bit Salt
    private const int KeySize = 32;   // 256-bit Key
    private const int Iterations = 100_000;

    /// <inheritdoc />
    public void CreatePasswordHash(string password, out string hash, out string salt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var saltBytes = RandomNumberGenerator.GetBytes(SaltSize);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        var hashBytes = pbkdf2.GetBytes(KeySize);

        salt = Convert.ToBase64String(saltBytes);
        hash = Convert.ToBase64String(hashBytes);
    }

    /// <inheritdoc />
    public bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash) || string.IsNullOrWhiteSpace(storedSalt))
        {
            return false;
        }

        try
        {
            var saltBytes = Convert.FromBase64String(storedSalt);
            var expectedHashBytes = Convert.FromBase64String(storedHash);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
            var actualHashBytes = pbkdf2.GetBytes(KeySize);

            // So sánh thời gian cố định (Fixed-time comparison) để phòng ngừa Timing attack
            return CryptographicOperations.FixedTimeEquals(actualHashBytes, expectedHashBytes);
        }
        catch
        {
            return false;
        }
    }
}

