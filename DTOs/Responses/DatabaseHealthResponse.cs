namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Thông tin trạng thái kiểm tra kết nối cơ sở dữ liệu SQL Server.
/// Đảm bảo tính bảo mật, tuyệt đối không tiết lộ thông tin mật khẩu hoặc ConnectionString.
/// </summary>
public class DatabaseHealthResponse
{
    /// <summary>
    /// Trạng thái kết nối: "Healthy" hoặc "Unhealthy".
    /// </summary>
    /// <example>Healthy</example>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Tên cơ sở dữ liệu đang kết nối tới.
    /// </summary>
    /// <example>App_Database</example>
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>
    /// Phiên bản của hệ quản trị cơ sở dữ liệu Microsoft SQL Server.
    /// </summary>
    /// <example>Microsoft SQL Server 2022</example>
    public string ServerVersion { get; set; } = string.Empty;

    /// <summary>
    /// Thời gian phản hồi của câu truy vấn kiểm tra (tính bằng mili-giây).
    /// </summary>
    /// <example>15.42</example>
    public double ResponseTimeMs { get; set; }

    /// <summary>
    /// Thời điểm kiểm tra (theo chuẩn UTC ISO-8601).
    /// </summary>
    /// <example>2026-10-30T07:49:30Z</example>
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}

