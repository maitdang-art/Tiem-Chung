namespace TiemChung.Infrastructure.Ai;

/// <summary>
/// Cấu hình kết nối LLM (mục "Ai"). Khóa API đặt bằng user-secrets/biến môi trường, không ghi vào appsettings:
/// <c>dotnet user-secrets set "Ai:ApiKey" "sk-ant-..."</c> hoặc biến môi trường <c>Ai__ApiKey</c>.
/// Mô hình, prompt hệ thống, nhiệt độ lấy từ bảng CauHinhAi (quản trị viên chỉnh trên giao diện).
/// </summary>
public class AiOptions
{
    public const string Section = "Ai";

    /// <summary>Để trống: dùng chế độ ngoại tuyến (trả lời từ tài liệu + Rule Engine, không gọi LLM).</summary>
    public string? ApiKey { get; set; }

    /// <summary>Để trống: dùng địa chỉ mặc định của Anthropic API.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Giới hạn token mỗi câu trả lời (gồm cả phần suy luận của mô hình).</summary>
    public int MaxTokens { get; set; } = 16000;

    public int TimeoutGiay { get; set; } = 120;

    /// <summary>Số lần SDK tự thử lại khi gặp lỗi tạm thời (429, 5xx, mất kết nối).</summary>
    public int MaxRetries { get; set; } = 2;

    /// <summary>Mức effort: low | medium | high | xhigh | max. Chat tư vấn ngắn nên mặc định "low" để trả lời nhanh; để trống thì dùng mặc định của mô hình.</summary>
    public string? Effort { get; set; } = "low";
}
