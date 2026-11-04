using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Payments;

/// <summary>Đăng ký cổng thanh toán trực tuyến (module Đặt lịch & thanh toán).</summary>
public static class PaymentRegistration
{
    /// <summary>
    /// Có VnPay:TmnCode + VnPay:HashSecret thì dùng VNPay; chưa có thì dùng cổng giả lập để chạy thử ở máy phát triển.
    /// </summary>
    public static IServiceCollection AddThanhToan(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(VnPayOptions.Section);
        services.Configure<VnPayOptions>(section);

        if ((section.Get<VnPayOptions>() ?? new VnPayOptions()).DaCauHinh)
            services.AddSingleton<IPaymentGateway, VnPayGateway>();
        else
            services.AddSingleton<IPaymentGateway, GiaLapPaymentGateway>();
        return services;
    }
}
