using TiemChung.Api.BackgroundJobs;
using TiemChung.Application.Options;

namespace TiemChung.Api.Common.Extensions;

/// <summary>Đăng ký các tác vụ chạy nền: nhắc lịch tiêm, mời tiêm TCMR, đóng phiếu quá hạn, gửi email.</summary>
public static class BackgroundJobExtensions
{
    public static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<NhacLichOptions>(config.GetSection(NhacLichOptions.Section));
        services.AddHostedService<NhacLichHostedService>();
        // Gửi email trong hàng đợi (OTP, nhắc lịch, mời tiêm…): luôn bật, chưa cấu hình SMTP thì ghi nội dung ra log
        services.AddHostedService<GuiEmailHostedService>();
        return services;
    }
}
