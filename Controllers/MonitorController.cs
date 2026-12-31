using System.Text.Json;
using API_AIDI.Data;
using API_AIDI.DTOs.Common;
using API_AIDI.Models;
using API_AIDI.Security;
using API_AIDI.Services.Implementations;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// API nội bộ cung cấp dữ liệu Real-time &amp; Lịch sử SQL Server cho trang /monitor.
/// Bắt buộc 2 lớp bảo mật: chỉ truy cập từ mạng LAN nội bộ VÀ xác thực bằng X-API-KEY / JWT.
/// </summary>
[ApiController]
[Route("api/monitor")]
[Authorize]
[ApiExplorerSettings(IgnoreApi = true)]
public class MonitorController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ApiMonitorStore _store;
    private readonly IDbConnectionFactory _connectionFactory;

    public MonitorController(ApiMonitorStore store, IDbConnectionFactory connectionFactory)
    {
        _store = store;
        _connectionFactory = connectionFactory;
    }

    private IActionResult? CheckLan()
    {
        if (!LanAccessHelper.IsLanAddress(HttpContext.Connection.RemoteIpAddress))
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail("Trang giám sát API chỉ cho phép truy cập từ mạng LAN nội bộ."));
        }
        return null;
    }

    [HttpGet("snapshot")]
    public IActionResult GetSnapshot([FromQuery] int take = 200)
    {
        var lanBlock = CheckLan();
        if (lanBlock != null) return lanBlock;

        return Ok(ApiResponse<object>.Ok(_store.GetLiveSnapshot(take), "Lấy dữ liệu giám sát thời gian thực thành công."));
    }

    [HttpGet("stream")]
    public async Task Stream(CancellationToken cancellationToken)
    {
        if (!LanAccessHelper.IsLanAddress(HttpContext.Connection.RemoteIpAddress))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            await Response.WriteAsync("Forbidden: LAN access only.", cancellationToken);
            return;
        }

        Response.ContentType = "text/event-stream; charset=utf-8";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no";

        var (clientId, reader) = _store.Subscribe();
        try
        {
            await Response.WriteAsync("event: connected\ndata: {\"status\":\"ok\"}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);

            while (!cancellationToken.IsCancellationRequested)
            {
                using var heartbeatCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                heartbeatCts.CancelAfter(TimeSpan.FromSeconds(15));

                try
                {
                    var entry = await reader.ReadAsync(heartbeatCts.Token);
                    var json = JsonSerializer.Serialize(entry, JsonOptions);
                    await Response.WriteAsync($"event: request\ndata: {json}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    // Gửi heartbeat giữ kết nối SSE không bị IIS/proxy đóng
                    await Response.WriteAsync(": ping\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Client đóng kết nối bình thường
        }
        finally
        {
            _store.Unsubscribe(clientId);
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? method,
        [FromQuery] string? statusGroup,
        [FromQuery] string? keyword,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var lanBlock = CheckLan();
        if (lanBlock != null) return lanBlock;

        if (pageIndex < 1) pageIndex = 1;
        pageSize = Math.Clamp(pageSize, 10, 200);
        var offset = (pageIndex - 1) * pageSize;

        var statusMin = statusGroup switch { "2xx" => 200, "3xx" => 300, "4xx" => 400, "5xx" => 500, "err" => 400, _ => (int?)null };
        var statusMax = statusGroup switch { "2xx" => 299, "3xx" => 399, "4xx" => 499, "5xx" => 599, "err" => 599, _ => (int?)null };

        var normalizedMethod = string.IsNullOrWhiteSpace(method) ? null : method.Trim().ToUpperInvariant();
        var normalizedKeyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();

        const string sql = @"
SELECT
    COUNT(1) OVER() AS TotalCount,
    Id, TimestampUtc, TimestampLocal, TraceId, Method, Path, QueryString,
    StatusCode, DurationMs, ClientIp, AuthType, CallerName, MaskedApiKey, UserAgent
FROM dbo.API_RequestLog WITH (NOLOCK)
WHERE (@FromDate IS NULL OR TimestampLocal >= @FromDate)
  AND (@ToDate IS NULL OR TimestampLocal <= @ToDate)
  AND (@Method IS NULL OR Method = @Method)
  AND (@StatusMin IS NULL OR StatusCode >= @StatusMin)
  AND (@StatusMax IS NULL OR StatusCode <= @StatusMax)
  AND (
        @Keyword IS NULL
        OR Path LIKE N'%' + @Keyword + N'%'
        OR TraceId LIKE N'%' + @Keyword + N'%'
        OR CallerName LIKE N'%' + @Keyword + N'%'
        OR ClientIp LIKE N'%' + @Keyword + N'%'
      )
ORDER BY Id DESC
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

        using var conn = await _connectionFactory.CreateOpenConnectionAsync("DefaultConnection", cancellationToken);
        var rows = (await conn.QueryAsync<HistoryRow>(new CommandDefinition(
            sql,
            new
            {
                FromDate = fromDate,
                ToDate = toDate,
                Method = normalizedMethod,
                StatusMin = statusMin,
                StatusMax = statusMax,
                Keyword = normalizedKeyword,
                Offset = offset,
                PageSize = pageSize
            },
            cancellationToken: cancellationToken
        ))).ToList();

        var totalCount = rows.Count > 0 ? rows[0].TotalCount : 0;
        var result = new PagedResult<ApiLogEntry>
        {
            Items = rows.Cast<ApiLogEntry>().ToList(),
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize
        };

        return Ok(ApiResponse<PagedResult<ApiLogEntry>>.Ok(result, "Lấy lịch sử gọi API thành công."));
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] string range = "24h", CancellationToken cancellationToken = default)
    {
        var lanBlock = CheckLan();
        if (lanBlock != null) return lanBlock;

        var fromTime = range.ToLowerInvariant() switch
        {
            "today" => DateTime.Today,
            "7d" => DateTime.Now.AddDays(-7),
            "30d" => DateTime.Now.AddDays(-30),
            _ => DateTime.Now.AddHours(-24)
        };

        const string sql = @"
SELECT
    COUNT(1) AS TotalRequests,
    SUM(CASE WHEN StatusCode >= 400 THEN 1 ELSE 0 END) AS TotalErrors,
    SUM(CASE WHEN StatusCode >= 500 THEN 1 ELSE 0 END) AS TotalServerErrors,
    ISNULL(AVG(CAST(DurationMs AS FLOAT)), 0) AS AvgDurationMs,
    ISNULL(MAX(DurationMs), 0) AS MaxDurationMs
FROM dbo.API_RequestLog WITH (NOLOCK)
WHERE TimestampLocal >= @FromTime;

SELECT TOP 10
    Method + N' ' + Path AS Endpoint,
    COUNT(1) AS [Count],
    SUM(CASE WHEN StatusCode >= 400 THEN 1 ELSE 0 END) AS ErrorCount,
    ROUND(AVG(CAST(DurationMs AS FLOAT)), 1) AS AvgMs,
    MAX(DurationMs) AS MaxMs
FROM dbo.API_RequestLog WITH (NOLOCK)
WHERE TimestampLocal >= @FromTime
GROUP BY Method, Path
ORDER BY COUNT(1) DESC;

SELECT
    CONVERT(NVARCHAR(16), DATEADD(HOUR, DATEDIFF(HOUR, 0, TimestampLocal), 0), 120) AS Bucket,
    COUNT(1) AS [Count],
    SUM(CASE WHEN StatusCode >= 400 THEN 1 ELSE 0 END) AS ErrorCount
FROM dbo.API_RequestLog WITH (NOLOCK)
WHERE TimestampLocal >= @FromTime
GROUP BY DATEADD(HOUR, DATEDIFF(HOUR, 0, TimestampLocal), 0)
ORDER BY Bucket ASC;";

        using var conn = await _connectionFactory.CreateOpenConnectionAsync("DefaultConnection", cancellationToken);
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new { FromTime = fromTime }, cancellationToken: cancellationToken));

        var kpi = await multi.ReadFirstAsync<dynamic>();
        var topEndpoints = (await multi.ReadAsync<dynamic>()).ToList();
        var timeline = (await multi.ReadAsync<dynamic>()).ToList();

        return Ok(ApiResponse<object>.Ok(new
        {
            range,
            fromTime,
            kpi,
            topEndpoints,
            timeline
        }, "Lấy thống kê tổng hợp thành công."));
    }

    private sealed class HistoryRow : ApiLogEntry
    {
        public int TotalCount { get; set; }
    }
}
