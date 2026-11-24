using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Email;

/// <summary>
/// Đánh thức tác vụ gửi email khi vừa có email mới (ví dụ mã OTP người dùng đang chờ).
/// Nhiều lần báo trước khi tác vụ kịp chạy chỉ tính là một lần.
/// </summary>
public sealed class TinHieuGuiEmail : ITinHieuGuiEmail
{
    private readonly SemaphoreSlim _tinHieu = new(0, 1);

    public void BaoCoEmailMoi()
    {
        try { _tinHieu.Release(); }
        catch (SemaphoreFullException) { /* đã có tín hiệu đang chờ xử lý */ }
    }

    public Task ChoAsync(TimeSpan toiDa, CancellationToken ct) => _tinHieu.WaitAsync(toiDa, ct);
}
