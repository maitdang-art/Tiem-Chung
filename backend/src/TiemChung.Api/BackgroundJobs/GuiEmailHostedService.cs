using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Services.ThongBaoNhacLich;

namespace TiemChung.Api.BackgroundJobs;

/// <summary>
/// Gửi email trong hàng đợi (bảng NhatKyEmail) qua <see cref="IHangDoiEmailService"/>: quét mỗi
/// <see cref="ChuKyQuet"/> hoặc chạy ngay khi có email mới (OTP người dùng đang chờ). Nghiệp vụ nằm ở tầng Application để test được.
/// </summary>
public class GuiEmailHostedService(
    IServiceScopeFactory scopeFactory, ITinHieuGuiEmail tinHieu, ILogger<GuiEmailHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan ChuKyQuet = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await GuiHetAsync(stoppingToken);
                await tinHieu.ChoAsync(ChuKyQuet, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Ứng dụng đang dừng; email chưa gửi vẫn nằm trong hàng đợi, lần khởi động sau gửi tiếp
        }
    }

    /// <summary>Gửi liên tiếp từng lô cho tới khi hàng đợi không còn email đến lượt.</summary>
    private async Task GuiHetAsync(CancellationToken ct)
    {
        try
        {
            int daXuLy;
            do
            {
                using var scope = scopeFactory.CreateScope();
                daXuLy = await scope.ServiceProvider.GetRequiredService<IHangDoiEmailService>().GuiLoAsync(ct);
            } while (daXuLy == HangDoiEmailService.CoLo);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Lỗi một lần quét (ví dụ mất kết nối CSDL) không làm dừng tác vụ; lần sau quét lại
            logger.LogError(ex, "Tác vụ gửi email bị lỗi");
        }
    }
}
