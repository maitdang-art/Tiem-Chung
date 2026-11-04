using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Ai;

/// <summary>
/// Dùng khi chưa cấu hình khóa AI: không gọi LLM mà soạn câu trả lời từ chính các đoạn tài liệu tìm được (RAG)
/// và dữ liệu Rule Engine – ứng dụng vẫn chạy thử/demo được đầy đủ.
/// </summary>
public class OfflineAiChatProvider : IAiChatProvider
{
    public Task<string> TraLoiAsync(AiYeuCau yeuCau, CancellationToken ct = default) =>
        Task.FromResult(NoiDungAi.SoanTraLoiTuNguCanh(yeuCau.NguCanh, NoiDungAi.GhiChuNgoaiTuyen));
}
