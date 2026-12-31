using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Dữ liệu đầu vào để tạo mới tài khoản gọi API.
/// </summary>
public class RegisterTaiKhoanRequest
{
    /// <summary>
    /// Tên đăng nhập duy nhất (chỉ gồm chữ, số, gạch dưới).
    /// </summary>
    /// <example>user_giamdinh</example>
    [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 100 ký tự.")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Tên đăng nhập chỉ chứa chữ cái, chữ số và gạch dưới (_).")]
    public string TenDangNhap { get; set; } = string.Empty;

    /// <summary>
    /// Mật khẩu đăng nhập (tối thiểu 6 ký tự).
    /// </summary>
    /// <example>Secret@2026</example>
    [Required(ErrorMessage = "Mật khẩu không được để trống.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có từ 6 đến 100 ký tự.")]
    public string MatKhau { get; set; } = string.Empty;

    /// <summary>
    /// Họ và tên đầy đủ hoặc tên phân hệ gọi API.
    /// </summary>
    /// <example>Nguyễn Văn Giám Định</example>
    [Required(ErrorMessage = "Họ tên không được để trống.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 200 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ Email liên hệ.
    /// </summary>
    /// <example>giamdinh@itsc.vn</example>
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string? Email { get; set; }

    /// <summary>
    /// Số điện thoại.
    /// </summary>
    /// <example>0912345678</example>
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    public string? SoDienThoai { get; set; }

    /// <summary>
    /// Vai trò người dùng: 'Admin', 'User' (Mặc định), 'APIClient'.
    /// </summary>
    /// <example>User</example>
    [StringLength(50, ErrorMessage = "Vai trò tối đa 50 ký tự.")]
    public string VaiTro { get; set; } = "User";

    /// <summary>
    /// Tự động sinh ApiKey ngẫu nhiên cho tài khoản này (true: có sinh ApiKey, false: không).
    /// </summary>
    /// <example>true</example>
    public bool SinhApiKey { get; set; } = true;
}

