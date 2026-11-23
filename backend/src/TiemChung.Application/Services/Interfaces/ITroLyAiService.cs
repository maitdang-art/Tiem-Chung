using TiemChung.Application.Common.Ai;
using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// Trợ lý AI = Rule Engine + LLM giải thích (RAG): ghép cấu hình AI đang dùng, đoạn tài liệu tìm được,
/// danh mục vaccine và lịch do Rule Engine tính thành prompt rồi gọi <c>IAiChatProvider</c>.
/// </summary>
public interface ITroLyAiService
{
    /// <summary>Trả lời tin nhắn cuối (của người dùng) trong <paramref name="hoiThoai"/>.</summary>
    /// <param name="maHoSo">Hồ sơ đang gắn với cuộc trò chuyện (đã kiểm tra quyền) – để đưa lịch tiêm vào ngữ cảnh.</param>
    Task<string> TraLoiAsync(string? maHoSo, IReadOnlyList<AiTinNhan> hoiThoai, CancellationToken ct = default);

    /// <summary>Giải thích kết quả Rule Engine của một hồ sơ cho phụ huynh.</summary>
    Task<string> GiaiThichLichAsync(string maHoSo, IReadOnlyList<MuiTiemDeXuatResponse> lich, CancellationToken ct = default);
}
