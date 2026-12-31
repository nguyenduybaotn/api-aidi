using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Dữ liệu yêu cầu đăng nhập hệ thống để nhận JWT Token.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Tên đăng nhập của tài khoản người dùng.
    /// </summary>
    /// <example>admin</example>
    [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 100 ký tự.")]
    public string TenDangNhap { get; set; } = string.Empty;

    /// <summary>
    /// Mật khẩu đăng nhập.
    /// </summary>
    /// <example>Admin@123</example>
    [Required(ErrorMessage = "Mật khẩu không được để trống.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu từ 6 đến 100 ký tự.")]
    public string MatKhau { get; set; } = string.Empty;
}

