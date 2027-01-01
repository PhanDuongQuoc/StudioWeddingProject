using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StudioWeddingServer.Exceptions;

namespace StudioWeddingServer.Middlewares;

public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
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
        if (context.Response.HasStarted)
        {
            _logger.LogWarning(exception, "Response đã bắt đầu trước khi xử lý ngoại lệ.");
            throw exception;
        }

        HttpStatusCode statusCode;
        string errorCode;
        string message;
        Dictionary<string, string[]>? validationErrors = null;
        string? detail = null;

        switch (exception)
        {
            case ValidationException validationEx:
                statusCode = HttpStatusCode.BadRequest;
                errorCode = "VALIDATION_ERROR";
                validationErrors = validationEx.Errors
                    .GroupBy(e => ToCamelCase(e.PropertyName))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
                message = validationEx.Errors.FirstOrDefault()?.ErrorMessage
                    ?? "Dữ liệu đầu vào không hợp lệ.";
                break;

            case AppException appEx:
                statusCode = appEx.StatusCode;
                errorCode = appEx.ErrorCode;
                message = appEx.Message;
                break;

            case KeyNotFoundException notFoundEx:
                statusCode = HttpStatusCode.NotFound;
                errorCode = "NOT_FOUND";
                message = string.IsNullOrWhiteSpace(notFoundEx.Message)
                    ? "Không tìm thấy tài nguyên yêu cầu."
                    : notFoundEx.Message;
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Forbidden;
                errorCode = "FORBIDDEN";
                message = "Bạn không có quyền thực hiện thao tác này.";
                break;

            case ArgumentException argEx:
                statusCode = HttpStatusCode.BadRequest;
                errorCode = "INVALID_ARGUMENT";
                message = argEx.Message;
                break;

            case DbUpdateException dbEx:
                statusCode = HttpStatusCode.Conflict;
                errorCode = "DATABASE_CONFLICT";
                message = "Không thể lưu dữ liệu do xung đột ràng buộc cơ sở dữ liệu.";
                detail = _env.IsDevelopment() ? dbEx.InnerException?.Message ?? dbEx.Message : null;
                _logger.LogWarning(dbEx, "DbUpdateException tại {Path} (TraceId: {TraceId})",
                    context.Request.Path, context.TraceIdentifier);
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                errorCode = "INTERNAL_SERVER_ERROR";
                message = "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";
                detail = _env.IsDevelopment() ? exception.Message : null;
                _logger.LogError(exception, "Unhandled exception tại {Method} {Path} (TraceId: {TraceId})",
                    context.Request.Method, context.Request.Path, context.TraceIdentifier);
                break;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = new
        {
            success = false,
            errorCode,
            message,
            errors = validationErrors,
            detail,
            traceId = context.TraceIdentifier,
            timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }

    private static string ToCamelCase(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName)) return "request";
        return char.ToLowerInvariant(propertyName[0]) + propertyName[1..];
    }
}

