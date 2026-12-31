namespace API_AIDI.Models;

/// <summary>
/// Đại diện cho bản ghi tài khoản trong bảng TaiKhoan_API phục vụ xác thực người dùng/ứng dụng gọi API.
/// </summary>
public class TaiKhoanApi
{
    /// <summary>
    /// Khóa chính tự tăng (Id).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tên đăng nhập duy nhất (Username).
    /// </summary>
    public string TenDangNhap { get; set; } = string.Empty;

    /// <summary>
    /// Mật khẩu đã được băm bảo mật (Hash).
    /// </summary>
    public string MatKhauHash { get; set; } = string.Empty;

    /// <summary>
    /// Chuỗi muối ngẫu nhiên (Salt) dùng cho giải thuật băm.
    /// </summary>
    public string MatKhauSalt { get; set; } = string.Empty;

    /// <summary>
    /// Họ và tên hoặc tên ứng dụng sử dụng tài khoản.
    /// </summary>
    public string HoTen { get; set; } = string.Empty;

    /// <summary>
    /// Email liên hệ.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Số điện thoại liên hệ.
    /// </summary>
    public string? SoDienThoai { get; set; }

    /// <summary>
    /// Khóa API Key dùng cho xác thực trực tiếp qua Header X-API-KEY.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// Vai trò (Phân quyền): 'Admin', 'User', 'APIClient'.
    /// </summary>
    public string VaiTro { get; set; } = "User";

    /// <summary>
    /// Trạng thái kích hoạt (1: Đang hoạt động, 0: Đã khóa).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Thời hạn hiệu lực của tài khoản (null = không giới hạn).
    /// </summary>
    public DateTime? NgayHetHan { get; set; }

    /// <summary>
    /// Thời điểm đăng nhập thành công gần nhất.
    /// </summary>
    public DateTime? LanDangNhapCuoi { get; set; }

    /// <summary>
    /// Thời điểm khởi tạo tài khoản.
    /// </summary>
    public DateTime NgayTao { get; set; }

    /// <summary>
    /// Ghi chú thêm về tài khoản.
    /// </summary>
    public string? GhiChu { get; set; }
}

