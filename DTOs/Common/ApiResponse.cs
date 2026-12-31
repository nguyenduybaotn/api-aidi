using System.Text.Json.Serialization;

namespace API_AIDI.DTOs.Common;

/// <summary>
/// Chuẩn hóa định dạng phản hồi JSON cho toàn bộ hệ thống API.
/// </summary>
/// <typeparam name="T">Kiểu dữ liệu của payload trả về.</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Cho biết yêu cầu đã được xử lý thành công hay thất bại.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// Thông báo tóm tắt kết quả xử lý.
    /// </summary>
    /// <example>Thao tác thành công.</example>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Dữ liệu kết quả trả về khi thành công (null khi thất bại hoặc không có dữ liệu).
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Danh sách chi tiết các lỗi (nếu có) khi xảy ra lỗi validation hoặc lỗi nghiệp vụ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Errors { get; set; }

    /// <summary>
    /// Mã định danh truy vết yêu cầu (Trace Identifier) phục vụ điều tra lỗi.
    /// </summary>
    /// <example>0HN0D18987G6R:00000001</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

    /// <summary>
    /// Tạo đối tượng phản hồi thành công có kèm dữ liệu.
    /// </summary>
    public static ApiResponse<T> Ok(T? data, string message = "Thao tác thành công.")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>
    /// Tạo đối tượng phản hồi thất bại kèm thông báo lỗi và danh sách chi tiết.
    /// </summary>
    public static ApiResponse<T> Fail(string message, List<string>? errors = null, string? traceId = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            TraceId = traceId
        };
    }
}

