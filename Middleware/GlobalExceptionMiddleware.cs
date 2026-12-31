using System.Net;
using System.Text.Json;
using API_AIDI.DTOs.Common;
using Microsoft.Data.SqlClient;

namespace API_AIDI.Middleware;

/// <summary>
/// Middleware xử lý ngoại lệ tập trung (Global Exception Handling) cho toàn bộ ứng dụng.
/// Đảm bảo mọi lỗi đều được chuẩn hóa theo định dạng ApiResponse JSON, ghi log chi tiết
/// và bảo vệ an toàn thông tin mật (không để lộ chuỗi kết nối, câu lệnh SQL hoặc stack trace ra bên ngoài).
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;

        // Ghi log toàn bộ lỗi chi tiết (bao gồm stack trace và thông điệp kỹ thuật) vào file log / console
        _logger.LogError(exception, "Unhandled Exception occurred during request. TraceId: {TraceId}, Path: {Path}, Method: {Method}",
            traceId, context.Request.Path, context.Request.Method);

        HttpStatusCode statusCode;
        string clientFriendlyMessage;
        List<string>? errors = null;

        switch (exception)
        {
            case KeyNotFoundException knf:
                statusCode = HttpStatusCode.NotFound;
                clientFriendlyMessage = knf.Message;
                break;

            case ArgumentException ae:
                statusCode = HttpStatusCode.BadRequest;
                clientFriendlyMessage = ae.Message;
                break;

            case InvalidOperationException ioe:
                statusCode = HttpStatusCode.BadRequest;
                clientFriendlyMessage = ioe.Message;
                break;

            case SqlException sqlEx when sqlEx.Number == 50000:
                // Mã 50000 là ngoại lệ nghiệp vụ do RAISERROR / THROW từ Stored Procedure sinh ra
                statusCode = HttpStatusCode.BadRequest;
                clientFriendlyMessage = sqlEx.Message;
                break;

            case SqlException sqlEx:
                statusCode = HttpStatusCode.InternalServerError;
                // Bảo mật: Tuyệt đối không gửi raw SQL error hoặc schema detail cho client
                clientFriendlyMessage = "Đã xảy ra sự cố trong quá trình giao tiếp với máy chủ cơ sở dữ liệu.";
                errors = [$"Mã lỗi SQL Server: {sqlEx.Number}. Vui lòng liên hệ quản trị viên với TraceId."];
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                clientFriendlyMessage = "Đã xảy ra lỗi không mong muốn trên máy chủ. Vui lòng thử lại sau.";
                break;
        }

        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<object>.Fail(clientFriendlyMessage, errors, traceId);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        var json = JsonSerializer.Serialize(response, jsonOptions);
        await context.Response.WriteAsync(json);
    }
}

