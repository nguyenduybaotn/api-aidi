using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Models;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Giao tiếp xử lý đăng nhập, xác thực danh tính và quản lý tài khoản API.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Xác thực đăng nhập qua TenDangNhap và MatKhau, sinh JWT Token.
    /// </summary>
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Đăng ký/Tạo mới tài khoản gọi API.
    /// </summary>
    Task<ApiResponse<TaiKhoanResponse>> RegisterAsync(RegisterTaiKhoanRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy thông tin tài khoản hiện tại theo Id.
    /// </summary>
    Task<ApiResponse<TaiKhoanResponse>> GetProfileByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Xác thực tài khoản thông qua ApiKey (cho các client tích hợp nền).
    /// </summary>
    Task<TaiKhoanApi?> ValidateApiKeyAsync(string apiKey, CancellationToken cancellationToken = default);
}

