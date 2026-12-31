namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Dữ liệu thông tin tài khoản API trả về client (an toàn, không lộ Hash/Salt mật khẩu).
/// </summary>
public class TaiKhoanResponse
{
    /// <summary>
    /// Định danh tài khoản.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Tên đăng nhập.
    /// </summary>
    /// <example>admin</example>
    public string TenDangNhap { get; set; } = string.Empty;

    /// <summary>
    /// Họ tên hoặc tên bộ phận sử dụng.
    /// </summary>
    /// <example>Quản trị viên Hệ thống</example>
    public string HoTen { get; set; } = string.Empty;

    /// <summary>
    /// Email liên hệ.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Số điện thoại.
    /// </summary>
    public string? SoDienThoai { get; set; }

    /// <summary>
    /// Khóa API Key (dùng cho tích hợp máy chủ hoặc Cron job).
    /// </summary>
    /// <example>ITSC-APIKEY-XXXX-XXXX-XXXX</example>
    public string? ApiKey { get; set; }

    /// <summary>
    /// Vai trò hệ thống ('Admin', 'User', 'APIClient').
    /// </summary>
    /// <example>Admin</example>
    public string VaiTro { get; set; } = string.Empty;

    /// <summary>
    /// Trạng thái hoạt động.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }

    /// <summary>
    /// Lần đăng nhập thành công gần nhất.
    /// </summary>
    public DateTime? LanDangNhapCuoi { get; set; }

    /// <summary>
    /// Ngày tạo tài khoản.
    /// </summary>
    public DateTime NgayTao { get; set; }
}

