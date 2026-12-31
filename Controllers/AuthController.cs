using System.Security.Claims;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Quản lý xác thực danh tính, đăng nhập nhận JWT Token và cấp phát tài khoản API.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ApiExplorerSettings(IgnoreApi = true)]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
    }

    /// <summary>
    /// Đăng nhập hệ thống bằng Tên đăng nhập và Mật khẩu để nhận JWT Access Token.
    /// </summary>
    /// <remarks>
    /// **Cách sử dụng Token nhận được:**
    /// - Thêm vào HTTP Header của các request kế tiếp:
    ///   `Authorization: Bearer {AccessToken}`
    /// - Hoặc bấm nút **Authorize (ổ khóa)** ở góc trên của trang Swagger UI và dán token vào.
    /// </remarks>
    /// <param name="request">Thông tin đăng nhập.</param>
    /// <param name="cancellationToken">CancellationToken từ client.</param>
    /// <returns>JWT Access Token kèm thông tin tài khoản.</returns>
    /// <response code="200">Đăng nhập thành công, trả về JWT Token.</response>
    /// <response code="400">Sai thông tin đăng nhập hoặc tài khoản bị khóa/hết hạn.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("Dữ liệu đăng nhập không hợp lệ.", errors));
        }

        var result = await _authService.LoginAsync(request, cancellationToken);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Đăng ký/Tạo mới một tài khoản truy cập API.
    /// </summary>
    /// <remarks>
    /// - Mật khẩu sẽ được tự động băm bảo mật bằng thuật toán **PBKDF2 SHA-256** kèm Salt trước khi lưu vào CSDL.
    /// - Hỗ trợ tự động sinh **ApiKey** để tích hợp cho các hệ thống ngầm / Cron job.
    /// </remarks>
    /// <param name="request">Dữ liệu tạo tài khoản mới.</param>
    /// <param name="cancellationToken">CancellationToken từ client.</param>
    /// <returns>Thông tin tài khoản vừa tạo (không lộ mật khẩu).</returns>
    /// <response code="201">Tạo tài khoản thành công.</response>
    /// <response code="400">Dữ liệu không hợp lệ hoặc tên đăng nhập đã tồn tại.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TaiKhoanResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterTaiKhoanRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("Dữ liệu đăng ký không hợp lệ.", errors));
        }

        var result = await _authService.RegisterAsync(request, cancellationToken);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Lấy thông tin hồ sơ của tài khoản đang đăng nhập hiện tại (yêu cầu gửi kèm JWT Token).
    /// </summary>
    /// <remarks>
    /// Đọc thông tin Claims từ JWT Bearer Token gửi lên trong Header `Authorization: Bearer ...`.
    /// </remarks>
    /// <param name="cancellationToken">CancellationToken từ client.</param>
    /// <returns>Thông tin tài khoản người dùng hiện hành.</returns>
    /// <response code="200">Lấy hồ sơ thành công.</response>
    /// <response code="401">Chưa đăng nhập hoặc Token không hợp lệ / đã hết hạn.</response>
    [HttpGet("profile")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<TaiKhoanResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userIdStr) || !int.TryParse(userIdStr, out var userId))
        {
            return Unauthorized(ApiResponse<object>.Fail("Không xác định được danh tính người dùng từ Token."));
        }

        var result = await _authService.GetProfileByIdAsync(userId, cancellationToken);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
