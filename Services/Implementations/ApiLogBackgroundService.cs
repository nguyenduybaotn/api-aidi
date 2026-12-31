using System.Data;
using API_AIDI.Data;
using API_AIDI.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// BackgroundService tự động tạo bảng dbo.API_RequestLog, ghi batch log bất đồng bộ bằng SqlBulkCopy
/// và định kỳ dọn dữ liệu cũ hơn 30 ngày.
/// </summary>
public sealed class ApiLogBackgroundService : BackgroundService
{
    private const int BatchSize = 50;
    private const int FlushIntervalSeconds = 3;
    private const int RetentionDays = 30;

    private readonly ApiMonitorStore _store;
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<ApiLogBackgroundService> _logger;
    private bool _tableEnsured;
    private DateTime _lastCleanupUtc = DateTime.MinValue;

    public ApiLogBackgroundService(
        ApiMonitorStore store,
        IDbConnectionFactory connectionFactory,
        ILogger<ApiLogBackgroundService> logger)
    {
        _store = store;
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await EnsureTableAsync(stoppingToken);

        var batch = new List<ApiLogEntry>(BatchSize);
        var reader = _store.DbQueueReader;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                cts.CancelAfter(TimeSpan.FromSeconds(FlushIntervalSeconds));

                try
                {
                    while (batch.Count < BatchSize)
                    {
                        var item = await reader.ReadAsync(cts.Token);
                        batch.Add(item);
                    }
                }
                catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
                {
                    // Hết thời gian chờ flush interval -> ghi batch hiện tại
                }

                if (batch.Count > 0)
                {
                    await FlushBatchAsync(batch, stoppingToken);
                    batch.Clear();
                }

                if ((DateTime.UtcNow - _lastCleanupUtc).TotalHours >= 6)
                {
                    await CleanupOldLogsAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong quá trình ghi batch log API vào SQL Server.");
                batch.Clear();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        // Flush nốt các bản ghi còn lại trước khi dừng ứng dụng
        while (reader.TryRead(out var leftover))
        {
            batch.Add(leftover);
            if (batch.Count >= BatchSize)
            {
                await FlushBatchAsync(batch, CancellationToken.None);
                batch.Clear();
            }
        }
        if (batch.Count > 0)
        {
            await FlushBatchAsync(batch, CancellationToken.None);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        if (_tableEnsured) return;

        const string sql = @"
IF OBJECT_ID(N'dbo.API_RequestLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.API_RequestLog (
        Id              BIGINT IDENTITY(1,1) PRIMARY KEY,
        TimestampUtc    DATETIME2(3) NOT NULL,
        TimestampLocal  DATETIME2(3) NOT NULL,
        TraceId         NVARCHAR(100) NULL,
        Method          NVARCHAR(10) NOT NULL,
        Path            NVARCHAR(500) NOT NULL,
        QueryString     NVARCHAR(1000) NULL,
        StatusCode      INT NOT NULL,
        DurationMs      INT NOT NULL,
        ClientIp        NVARCHAR(64) NULL,
        AuthType        NVARCHAR(32) NULL,
        CallerName      NVARCHAR(150) NULL,
        MaskedApiKey    NVARCHAR(64) NULL,
        UserAgent       NVARCHAR(300) NULL
    );

    CREATE INDEX IX_API_RequestLog_TimestampLocal ON dbo.API_RequestLog (TimestampLocal DESC);
    CREATE INDEX IX_API_RequestLog_StatusCode ON dbo.API_RequestLog (StatusCode, TimestampLocal DESC);
    CREATE INDEX IX_API_RequestLog_Path ON dbo.API_RequestLog (Path, TimestampLocal DESC);
END";

        try
        {
            using var conn = await _connectionFactory.CreateOpenConnectionAsync("DefaultConnection", cancellationToken);
            await conn.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
            _tableEnsured = true;
            _logger.LogInformation("Đã sẵn sàng bảng dbo.API_RequestLog.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Chưa thể khởi tạo bảng dbo.API_RequestLog lúc startup, sẽ thử lại khi ghi log.");
        }
    }

    private async Task FlushBatchAsync(List<ApiLogEntry> batch, CancellationToken cancellationToken)
    {
        if (!_tableEnsured)
        {
            await EnsureTableAsync(cancellationToken);
            if (!_tableEnsured) return;
        }

        var table = new DataTable();
        table.Columns.Add("TimestampUtc", typeof(DateTime));
        table.Columns.Add("TimestampLocal", typeof(DateTime));
        table.Columns.Add("TraceId", typeof(string));
        table.Columns.Add("Method", typeof(string));
        table.Columns.Add("Path", typeof(string));
        table.Columns.Add("QueryString", typeof(string));
        table.Columns.Add("StatusCode", typeof(int));
        table.Columns.Add("DurationMs", typeof(int));
        table.Columns.Add("ClientIp", typeof(string));
        table.Columns.Add("AuthType", typeof(string));
        table.Columns.Add("CallerName", typeof(string));
        table.Columns.Add("MaskedApiKey", typeof(string));
        table.Columns.Add("UserAgent", typeof(string));

        foreach (var e in batch)
        {
            table.Rows.Add(
                e.TimestampUtc,
                e.TimestampLocal,
                Trunc(e.TraceId, 100),
                Trunc(e.Method, 10),
                Trunc(e.Path, 500),
                Trunc(e.QueryString, 1000) ?? (object)DBNull.Value,
                e.StatusCode,
                e.DurationMs,
                Trunc(e.ClientIp, 64) ?? (object)DBNull.Value,
                Trunc(e.AuthType, 32) ?? (object)DBNull.Value,
                Trunc(e.CallerName, 150) ?? (object)DBNull.Value,
                Trunc(e.MaskedApiKey, 64) ?? (object)DBNull.Value,
                Trunc(e.UserAgent, 300) ?? (object)DBNull.Value
            );
        }

        using var conn = (SqlConnection)await _connectionFactory.CreateOpenConnectionAsync("DefaultConnection", cancellationToken);
        using var bulk = new SqlBulkCopy(conn)
        {
            DestinationTableName = "dbo.API_RequestLog",
            BatchSize = batch.Count,
            BulkCopyTimeout = 15
        };

        foreach (DataColumn col in table.Columns)
        {
            bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);
        }

        await bulk.WriteToServerAsync(table, cancellationToken);
    }

    private async Task CleanupOldLogsAsync(CancellationToken cancellationToken)
    {
        try
        {
            const string sql = @"
DELETE TOP (5000) FROM dbo.API_RequestLog
WHERE TimestampLocal < DATEADD(DAY, -@Days, GETDATE());";

            using var conn = await _connectionFactory.CreateOpenConnectionAsync("DefaultConnection", cancellationToken);
            var deleted = await conn.ExecuteAsync(new CommandDefinition(sql, new { Days = RetentionDays }, cancellationToken: cancellationToken));
            _lastCleanupUtc = DateTime.UtcNow;
            if (deleted > 0)
            {
                _logger.LogInformation("Đã dọn {Count} dòng log API cũ hơn {Days} ngày.", deleted, RetentionDays);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể dọn dữ liệu cũ trong dbo.API_RequestLog.");
        }
    }

    private static string? Trunc(string? val, int maxLen)
        => string.IsNullOrEmpty(val) ? val : (val.Length <= maxLen ? val : val[..maxLen]);
}
