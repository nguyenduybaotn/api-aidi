using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Models;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Security;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai dịch vụ xác thực tài khoản và phát hành JWT Token từ bảng TaiKhoan_API.
/// </summary>
public class AuthService : IAuthService
{
    private readonly ITaiKhoanApiRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        ITaiKhoanApiRepository repository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<AuthService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _jwtTokenGenerator = jwtTokenGenerator ?? throw new ArgumentNullException(nameof(jwtTokenGenerator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var username = request.TenDangNhap.Trim();
        _logger.LogInformation("Xử lý yêu cầu đăng nhập từ tài khoản: {Username}", username);

        // 1. Tìm tài khoản trong database
        var user = await _repository.GetByTenDangNhapAsync(username, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("Đăng nhập thất bại: Tài khoản '{Username}' không tồn tại.", username);
            return ApiResponse<LoginResponse>.Fail("Tên đăng nhập hoặc mật khẩu không chính xác.");
        }

        // 2. Kiểm tra trạng thái hoạt động
        if (!user.IsActive)
        {
            _logger.LogWarning("Đăng nhập thất bại: Tài khoản '{Username}' đang bị khóa (IsActive = 0).", username);
            return ApiResponse<LoginResponse>.Fail("Tài khoản của bạn đã bị khóa hoặc tạm ngưng hoạt động. Vui lòng liên hệ quản trị viên.");
        }

        // 3. Kiểm tra thời hạn hiệu lực
        if (user.NgayHetHan.HasValue && user.NgayHetHan.Value < DateTime.UtcNow)
        {
            _logger.LogWarning("Đăng nhập thất bại: Tài khoản '{Username}' đã hết hạn vào ngày {Expiry}.", username, user.NgayHetHan);
            return ApiResponse<LoginResponse>.Fail("Tài khoản API của bạn đã hết hạn sử dụng. Vui lòng gia hạn tài khoản.");
        }

        // 4. Kiểm tra mật khẩu bằng giải thuật PBKDF2
        var isPasswordValid = _passwordHasher.VerifyPassword(request.MatKhau, user.MatKhauHash, user.MatKhauSalt);
        if (!isPasswordValid)
        {
            _logger.LogWarning("Đăng nhập thất bại: Sai mật khẩu cho tài khoản '{Username}'.", username);
            return ApiResponse<LoginResponse>.Fail("Tên đăng nhập hoặc mật khẩu không chính xác.");
        }

        // 5. Cập nhật thời điểm đăng nhập gần nhất
        await _repository.UpdateLastLoginAsync(user.Id, cancellationToken);

        // 6. Sinh JWT Access Token
        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);
        var expiresInSeconds = (int)(expiresAt - DateTime.UtcNow).TotalSeconds;

        _logger.LogInformation("Đăng nhập thành công cho tài khoản '{Username}'. Token có hiệu lực đến {Expiry}.", username, expiresAt);

        var loginResponse = new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresInSeconds = expiresInSeconds,
            ExpiresAtUtc = expiresAt,
            User = MapToResponse(user)
        };

        return ApiResponse<LoginResponse>.Ok(loginResponse, "Đăng nhập thành công. Hãy sử dụng AccessToken trong Header: Authorization: Bearer {token}");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<TaiKhoanResponse>> RegisterAsync(RegisterTaiKhoanRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var username = request.TenDangNhap.Trim();

        // 1. Kiểm tra trùng tên đăng nhập
        var exists = await _repository.ExistsByTenDangNhapAsync(username, cancellationToken);
        if (exists)
        {
            return ApiResponse<TaiKhoanResponse>.Fail($"Tên đăng nhập '{username}' đã được sử dụng. Vui lòng chọn tên khác.");
        }

        // 2. Băm mật khẩu an toàn
        _passwordHasher.CreatePasswordHash(request.MatKhau, out var hash, out var salt);

        // 3. Tùy chọn sinh API Key ngẫu nhiên
        string? apiKey = null;
        if (request.SinhApiKey)
        {
            apiKey = $"ITSC-{Guid.NewGuid():N}".ToUpperInvariant();
        }

        var newAccount = new TaiKhoanApi
        {
            TenDangNhap = username,
            MatKhauHash = hash,
            MatKhauSalt = salt,
            HoTen = request.HoTen.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            SoDienThoai = string.IsNullOrWhiteSpace(request.SoDienThoai) ? null : request.SoDienThoai.Trim(),
            ApiKey = apiKey,
            VaiTro = string.IsNullOrWhiteSpace(request.VaiTro) ? "User" : request.VaiTro.Trim(),
            IsActive = true,
            NgayTao = DateTime.UtcNow
        };

        var createdId = await _repository.CreateAsync(newAccount, cancellationToken);
        newAccount.Id = createdId;

        _logger.LogInformation("Đã khởi tạo thành công tài khoản API mới: Id={Id}, Username={Username}", createdId, username);

        return ApiResponse<TaiKhoanResponse>.Ok(MapToResponse(newAccount), "Tạo mới tài khoản API thành công.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<TaiKhoanResponse>> GetProfileByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);
        if (user == null)
        {
            return ApiResponse<TaiKhoanResponse>.Fail("Không tìm thấy thông tin tài khoản người dùng.");
        }

        return ApiResponse<TaiKhoanResponse>.Ok(MapToResponse(user), "Lấy thông tin tài khoản thành công.");
    }

    /// <inheritdoc />
    public async Task<TaiKhoanApi?> ValidateApiKeyAsync(string apiKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(apiKey)) return null;

        var user = await _repository.GetByApiKeyAsync(apiKey.Trim(), cancellationToken);
        if (user != null && user.IsActive && (!user.NgayHetHan.HasValue || user.NgayHetHan.Value >= DateTime.UtcNow))
        {
            return user;
        }

        return null;
    }

    private static TaiKhoanResponse MapToResponse(TaiKhoanApi user)
    {
        return new TaiKhoanResponse
        {
            Id = user.Id,
            TenDangNhap = user.TenDangNhap,
            HoTen = user.HoTen,
            Email = user.Email,
            SoDienThoai = user.SoDienThoai,
            ApiKey = user.ApiKey,
            VaiTro = user.VaiTro,
            IsActive = user.IsActive,
            LanDangNhapCuoi = user.LanDangNhapCuoi,
            NgayTao = user.NgayTao
        };
    }
}

