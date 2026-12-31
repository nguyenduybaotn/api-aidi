namespace API_AIDI.Models;

/// <summary>
/// Bản ghi thông tin một lần gọi API (không lưu mật khẩu hay API key đầy đủ)
/// </summary>
public class ApiLogEntry
{
    public long? Id { get; set; }
    public DateTime TimestampUtc { get; set; }
    public DateTime TimestampLocal { get; set; }
    public string TraceId { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? QueryString { get; set; }
    public int StatusCode { get; set; }
    public int DurationMs { get; set; }
    public string? ClientIp { get; set; }
    public string? AuthType { get; set; }
    public string? CallerName { get; set; }
    public string? MaskedApiKey { get; set; }
    public string? UserAgent { get; set; }
}
