using System.Diagnostics;
using API_AIDI.Data;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Responses;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller kiểm tra tình trạng hoạt động của hệ sinh thái API và cơ sở dữ liệu SQL Server.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    private static readonly DateTime AppStartTime = DateTime.UtcNow;
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        IDbConnectionFactory connectionFactory, 
        IWebHostEnvironment env,
        ILogger<HealthController> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _env = env ?? throw new ArgumentNullException(nameof(env));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Kiểm tra trạng thái hoạt động tổng quan của ứng dụng Web API.
    /// </summary>
    /// <remarks>
    /// Dùng cho hệ thống giám sát (Load Balancer, Uptime Kuma, Prometheus) để xác định ứng dụng có sẵn sàng nhận request hay không.
    /// </remarks>
    /// <returns>Trạng thái hệ thống, môi trường hoạt động và thời gian máy chủ.</returns>
    /// <response code="200">Hệ thống API đang chạy bình thường.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult GetSystemHealth()
    {
        var uptime = DateTime.UtcNow - AppStartTime;

        var healthData = new
        {
            Status = "Healthy",
            Environment = _env.EnvironmentName,
            ServerTimeUtc = DateTime.UtcNow,
            Uptime = $"{uptime.Days}d {uptime.Hours}h {uptime.Minutes}m {uptime.Seconds}s",
            Framework = ".NET 8 LTS"
        };

        return Ok(ApiResponse<object>.Ok(healthData, "Dịch vụ Web API đang vận hành ổn định."));
    }

    /// <summary>
    /// Kiểm tra kết nối thực tế tới máy chủ cơ sở dữ liệu SQL Server.
    /// </summary>
    /// <remarks>
    /// Thực hiện truy vấn `SELECT 1` và truy xuất metadata phiên bản SQL Server.
    /// Endpoint này đảm bảo an toàn, không làm lộ mật khẩu, chuỗi kết nối hoặc thông tin nhạy cảm.
    /// </remarks>
    /// <param name="cancellationToken">CancellationToken từ client.</param>
    /// <returns>Báo cáo tình trạng kết nối CSDL và độ trễ phản hồi (latency ms).</returns>
    /// <response code="200">Kết nối cơ sở dữ liệu thành công, trạng thái Healthy.</response>
    /// <response code="503">Không thể kết nối đến máy chủ SQL Server, trạng thái Unhealthy.</response>
    [HttpGet("database")]
    [ProducesResponseType(typeof(ApiResponse<DatabaseHealthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DatabaseHealthResponse>), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetDatabaseHealth(CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                SELECT 1;
                SELECT DB_NAME() AS DbName, @@VERSION AS ServerVersion;
            ";

            var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
            using var multi = await connection.QueryMultipleAsync(command);
            var ping = await multi.ReadSingleAsync<int>();
            var info = await multi.ReadSingleAsync<dynamic>();

            stopwatch.Stop();

            string dbName = info.DbName ?? "App_Database";
            string versionRaw = info.ServerVersion ?? "Microsoft SQL Server";
            string version = versionRaw.Split('\n')[0].Trim();

            var healthData = new DatabaseHealthResponse
            {
                Status = ping == 1 ? "Healthy" : "Unhealthy",
                DatabaseName = dbName,
                ServerVersion = version,
                ResponseTimeMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2),
                TimestampUtc = DateTime.UtcNow
            };

            return Ok(ApiResponse<DatabaseHealthResponse>.Ok(healthData, "Kết nối cơ sở dữ liệu SQL Server hoạt động bình thường."));
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Lỗi kiểm tra kết nối database SQL Server.");

            var healthData = new DatabaseHealthResponse
            {
                Status = "Unhealthy",
                ResponseTimeMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2),
                TimestampUtc = DateTime.UtcNow
            };

            return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                ApiResponse<DatabaseHealthResponse>.Fail("Không thể kết nối hoặc truy vấn cơ sở dữ liệu SQL Server.",
                    ["Vui lòng kiểm tra địa chỉ mạng, cổng kết nối và dịch vụ SQL Server."], null));
        }
    }
}
