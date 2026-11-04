using TiemChung.Application.Common.Ai;

namespace TiemChung.Application.Common.Interfaces;

/// <summary>
/// Mô hình ngôn ngữ (LLM) trả lời một lượt hội thoại. Cài đặt ở Infrastructure/Ai:
/// Anthropic Claude khi có khóa <c>Ai:ApiKey</c>, nếu không thì bản ngoại tuyến trả lời từ tài liệu + Rule Engine.
/// </summary>
public interface IAiChatProvider
{
    Task<string> TraLoiAsync(AiYeuCau yeuCau, CancellationToken ct = default);
}

/// <summary>Tài liệu tri thức mẫu đóng gói sẵn trong ứng dụng (nạp bằng chức năng "Nạp tài liệu mẫu").</summary>
public interface IKhoTaiLieuMau
{
    IReadOnlyList<TaiLieuMau> LayDanhSach();
}

public record TaiLieuMau(string TenTaiLieu, string LoaiTaiLieu, string TenTep, string NoiDung);
