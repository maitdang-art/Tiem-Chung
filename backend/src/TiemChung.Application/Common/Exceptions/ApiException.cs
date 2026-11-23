namespace TiemChung.Application.Common.Exceptions;

/// <summary>
/// Lỗi nghiệp vụ có chủ đích. Middleware chuyển thành ApiErrorResponse với đúng mã HTTP;
/// message được hiển thị thẳng cho người dùng nên viết tiếng Việt, rõ nghĩa.
/// </summary>
public class ApiException(string message, int statusCode, IReadOnlyDictionary<string, string[]>? errors = null)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public IReadOnlyDictionary<string, string[]>? Errors { get; } = errors;
}

public class BadRequestException(string message, IReadOnlyDictionary<string, string[]>? errors = null)
    : ApiException(message, 400, errors)
{
    /// <summary>Lỗi gắn vào một trường của form (frontend hiển thị dưới ô nhập).</summary>
    public static BadRequestException Truong(string truong, string message) =>
        new(message, new Dictionary<string, string[]> { [truong] = [message] });
}

public class UnauthorizedException(string message) : ApiException(message, 401);

public class ForbiddenException(string message) : ApiException(message, 403);

public class NotFoundException(string message) : ApiException(message, 404);

/// <summary>Xung đột trạng thái: hết chỗ, đã tồn tại, phiếu không ở trạng thái cho phép…</summary>
public class ConflictException(string message) : ApiException(message, 409);

public class TooManyRequestsException(string message) : ApiException(message, 429);

/// <summary>
/// Cảnh báo cần người dùng xác nhận (không phải lỗi chặn): trả 409 kèm <c>errors.canhBao</c>.
/// Giao diện hiện danh sách cảnh báo; người dùng đồng ý thì gửi lại kèm cờ bỏ qua cảnh báo.
/// </summary>
public class CanhBaoException(IReadOnlyList<string> dsCanhBao)
    : ApiException("Dữ liệu có điểm cần xác nhận trước khi lưu.", 409,
        new Dictionary<string, string[]> { [Khoa] = [.. dsCanhBao] })
{
    public const string Khoa = "canhBao";
}
