using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Models;

namespace TiemChung.Api.Common.Middlewares;

/// <summary>Chuyển mọi exception thành ApiErrorResponse. Lỗi nghiệp vụ (ApiException) giữ nguyên message.</summary>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ApiException ex)
        {
            await WriteAsync(context, ex.StatusCode, ex.Message, ex.Errors);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client đã hủy request – không cần ghi lỗi
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi không xử lý được: {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(context, StatusCodes.Status500InternalServerError, "Lỗi hệ thống, vui lòng thử lại sau.", null);
        }
    }

    private static Task WriteAsync(HttpContext context, int status, string message, IReadOnlyDictionary<string, string[]>? errors)
    {
        if (context.Response.HasStarted) return Task.CompletedTask;
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new ApiErrorResponse
        {
            StatusCode = status, Message = message, Errors = errors, TraceId = context.TraceIdentifier,
        });
    }
}
