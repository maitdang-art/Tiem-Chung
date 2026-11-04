using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Tests.Infrastructure;

/// <summary>LLM giả: ghi lại yêu cầu và trả câu trả lời cố định – test không bao giờ gọi API thật.</summary>
public class FakeAiChatProvider : IAiChatProvider
{
    public const string TraLoiMau = "Trả lời từ AI giả.";

    public List<AiYeuCau> DaNhan { get; } = [];

    public Task<string> TraLoiAsync(AiYeuCau yeuCau, CancellationToken ct = default)
    {
        DaNhan.Add(yeuCau);
        return Task.FromResult(TraLoiMau);
    }
}

public class FakeKhoTaiLieuMau : IKhoTaiLieuMau
{
    public IReadOnlyList<TaiLieuMau> LayDanhSach() =>
    [
        new("Tài liệu mẫu test", "HUONG_DAN_Y_KHOA", "mau.md",
            "# Theo dõi sau tiêm\nỞ lại cơ sở tiêm chủng ít nhất 30 phút, theo dõi tại nhà 24 giờ."),
    ];
}
