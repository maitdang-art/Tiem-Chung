using System.Text.Json.Serialization;

namespace TiemChung.Application.Common.Models;

/// <summary>Khung phản hồi chung của mọi API thành công.</summary>
public class ApiResponse<T>
{
    public int StatusCode { get; set; } = 200;
    public bool Success { get; set; } = true;
    public string Message { get; set; } = "Thành công";
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Thành công") => new() { Data = data, Message = message };
}

/// <summary>Khung phản hồi khi có lỗi (do middleware trả về).</summary>
public class ApiErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string TraceId { get; set; } = string.Empty;

    /// <summary>Lỗi theo từng trường khi dữ liệu gửi lên không hợp lệ.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? Errors { get; set; }
}
