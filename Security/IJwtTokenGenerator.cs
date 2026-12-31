using API_AIDI.Models;

namespace API_AIDI.Security;

/// <summary>
/// Giao tiếp khởi tạo JWT Access Token cho tài khoản đăng nhập.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Sinh chuỗi JWT Token và ngày giờ hết hạn dựa trên thông tin tài khoản.
    /// </summary>
    (string Token, DateTime ExpiresAtUtc) GenerateToken(TaiKhoanApi user);
}

