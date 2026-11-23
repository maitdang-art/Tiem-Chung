using Microsoft.Extensions.Options;
using TiemChung.Application.Options;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Application.Services.ThongBaoNhacLich;

namespace TiemChung.Api.BackgroundJobs;

/// <summary>
/// Định kỳ gọi <see cref="INhacLichService"/> (nhắc lịch), <see cref="IMoiTiemService"/> (tự động mời tiêm TCMR) và <see cref="IPhieuQuaHanService"/> (đóng lịch hẹn quá hạn).
/// Nghiệp vụ nằm ở tầng Application để test được.
/// </summary>
public class NhacLichHostedService(
    IServiceScopeFactory scopeFactory, IOptions<NhacLichOptions> options, ILogger<NhacLichHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var o = options.Value;
        if (!o.BatTat) return;
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(o.TreKhoiDongGiay), stoppingToken);
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(Math.Max(1, o.ChuKyPhut)));
            do
            {
                await ChayMotLanAsync(stoppingToken);
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // Ứng dụng đang dừng
        }
    }

    private async Task ChayMotLanAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var ketQua = await scope.ServiceProvider.GetRequiredService<INhacLichService>().ChayAsync(ct);
            if (ketQua.Tong > 0)
                logger.LogInformation("Nhắc lịch: {LichHen} nhắc lịch hẹn, {MuiTiep} nhắc mũi tiếp", ketQua.NhacLichHen, ketQua.NhacMuiTiep);
            var soMoi = await scope.ServiceProvider.GetRequiredService<IMoiTiemService>().TuDongMoiAsync(options.Value.SoNgayMoiTruoc, ct);
            if (soMoi > 0) logger.LogInformation("Tự động mời tiêm chủng mở rộng: {SoLoiMoi} hồ sơ", soMoi);
            var soQuaHan = await scope.ServiceProvider.GetRequiredService<IPhieuQuaHanService>().DongPhieuQuaHanAsync(ct: ct);
            if (soQuaHan > 0) logger.LogInformation("Đã đóng {SoPhieu} lịch hẹn quá hạn", soQuaHan);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Lỗi một lần chạy không được làm dừng tác vụ; lần sau chạy lại (không gửi trùng)
            logger.LogError(ex, "Tác vụ nhắc lịch tiêm bị lỗi");
        }
    }
}
