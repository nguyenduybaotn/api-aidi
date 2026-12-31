using System.Security.Claims;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Middleware;

/// <summary>
/// Middleware hỗ trợ xác thực thông qua API Key (Header: X-API-KEY).
/// Cho phép các ứng dụng desktop WinForms, hệ thống ERP hoặc Cron job kết nối trực tiếp
/// mà không bắt buộc phải gọi API Login để lấy JWT Token.
/// </summary>
public class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-API-KEY";
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuthService authService)
    {
        // 1. Kiểm tra xem request có gửi Header X-API-KEY hay không
        if (context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey) &&
            !string.IsNullOrWhiteSpace(extractedApiKey))
        {
            var user = await authService.ValidateApiKeyAsync(extractedApiKey.ToString(), context.RequestAborted);
            if (user != null)
            {
                // Khởi tạo ClaimsPrincipal đại diện cho tài khoản xác thực qua API Key
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.TenDangNhap),
                    new(ClaimTypes.GivenName, user.HoTen),
                    new(ClaimTypes.Role, user.VaiTro),
                    new("AuthenticationType", "ApiKey")
                };

                var identity = new ClaimsIdentity(claims, "ApiKeyScheme");
                context.User = new ClaimsPrincipal(identity);
            }
        }

        await _next(context);
    }
}

