using API_AIDI.Models;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Giao tiếp cơ sở dữ liệu cho bảng TaiKhoan_API.
/// </summary>
public interface ITaiKhoanApiRepository
{
    /// <summary>
    /// Lấy thông tin tài khoản theo tên đăng nhập (TenDangNhap).
    /// </summary>
    Task<TaiKhoanApi?> GetByTenDangNhapAsync(string tenDangNhap, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy thông tin tài khoản theo ApiKey.
    /// </summary>
    Task<TaiKhoanApi?> GetByApiKeyAsync(string apiKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy thông tin tài khoản theo Id.
    /// </summary>
    Task<TaiKhoanApi?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Kiểm tra tên đăng nhập đã tồn tại hay chưa.
    /// </summary>
    Task<bool> ExistsByTenDangNhapAsync(string tenDangNhap, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tạo mới một bản ghi tài khoản vào bảng TaiKhoan_API.
    /// </summary>
    Task<int> CreateAsync(TaiKhoanApi taiKhoan, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cập nhật thời điểm đăng nhập thành công gần nhất (LanDangNhapCuoi).
    /// </summary>
    Task<bool> UpdateLastLoginAsync(int id, CancellationToken cancellationToken = default);
}

