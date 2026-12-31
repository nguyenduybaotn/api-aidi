namespace API_AIDI.Security;

/// <summary>
/// Giao tiếp băm và xác thực mật khẩu người dùng theo chuẩn NIST PBKDF2.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Băm mật khẩu thô và sinh chuỗi muối ngẫu nhiên (Salt).
    /// </summary>
    void CreatePasswordHash(string password, out string hash, out string salt);

    /// <summary>
    /// Kiểm tra mật khẩu thô người dùng nhập vào so với mã Hash và Salt lưu trong cơ sở dữ liệu.
    /// </summary>
    bool VerifyPassword(string password, string storedHash, string storedSalt);
}

