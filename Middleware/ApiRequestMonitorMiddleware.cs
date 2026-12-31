using System.Diagnostics;
using System.Security.Claims;
using System.Text.RegularExpressions;
using API_AIDI.Models;
using API_AIDI.Security;
using API_AIDI.Services.Implementations;

namespace API_AIDI.Middleware;

/// <summary>
/// Middleware ghi nhận mọi request gọi tới /api/* (trừ /api/monitor/*) theo thời gian thực
/// và đẩy bất đồng bộ vào ApiMonitorStore (Ring Buffer + SSE + SQL Server queue).
/// </summary>
public sealed partial class ApiRequestMonitorMiddleware
{
    private const string ApiKeyHeaderName = "X-API-KEY";
    private readonly RequestDelegate _next;
    private readonly ApiMonitorStore _store;

    public ApiRequestMonitorMiddleware(RequestDelegate next, ApiMonitorStore store)
    {
        _next = next;
        _store = store;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Chỉ theo dõi các route /api/* và bỏ qua /api/monitor/* để tránh vòng lặp log
        if (!path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/api/monitor", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        var utcNow = DateTime.UtcNow;
        var localNow = DateTime.Now;
        int? overrideStatus = null;

        try
        {
            await _next(context);
        }
        catch
        {
            overrideStatus = StatusCodes.Status500InternalServerError;
            throw;
        }
        finally
        {
            sw.Stop();

            var authType = context.User.FindFirstValue("AuthenticationType")
                           ?? (context.User.Identity?.IsAuthenticated == true ? context.User.Identity.AuthenticationType : "Anonymous");

            string? maskedKey = null;
            if (context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var rawKey) && !string.IsNullOrWhiteSpace(rawKey))
            {
                maskedKey = LanAccessHelper.MaskApiKey(rawKey.ToString());
            }

            var entry = new ApiLogEntry
            {
                TimestampUtc = utcNow,
                TimestampLocal = localNow,
                TraceId = context.TraceIdentifier,
                Method = context.Request.Method,
                Path = path,
                QueryString = SanitizeQuery(context.Request.QueryString.Value),
                StatusCode = overrideStatus ?? context.Response.StatusCode,
                DurationMs = (int)sw.ElapsedMilliseconds,
                ClientIp = LanAccessHelper.FormatIp(context.Connection.RemoteIpAddress),
                AuthType = authType,
                CallerName = context.User.Identity?.Name,
                MaskedApiKey = maskedKey,
                UserAgent = context.Request.Headers.UserAgent.ToString()
            };

            _store.Record(entry);
        }
    }

    private static string? SanitizeQuery(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;
        return SensitiveQueryRegex().Replace(query, "$1=***");
    }

    [GeneratedRegex(@"([?&](?:api_?key|token|password|matkhau|secret))=([^&]*)", RegexOptions.IgnoreCase)]
    private static partial Regex SensitiveQueryRegex();
}
