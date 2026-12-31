namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Kết quả phản hồi khi đăng nhập thành công kèm JWT Access Token.
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// Chuỗi JWT Access Token dùng cho xác thực các API bảo vệ.
    /// Gửi kèm Header: Authorization: Bearer {AccessToken}
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Loại Token xác thực (mặc định: Bearer).
    /// </summary>
    /// <example>Bearer</example>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Thời gian sống của Token tính bằng giây (ví dụ: 86400 = 24 giờ).
    /// </summary>
    /// <example>86400</example>
    public int ExpiresInSeconds { get; set; }

    /// <summary>
    /// Thời điểm Token hết hạn (theo chuẩn UTC).
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>
    /// Thông tin tài khoản người dùng đăng nhập.
    /// </summary>
    public TaiKhoanResponse User { get; set; } = default!;
}

