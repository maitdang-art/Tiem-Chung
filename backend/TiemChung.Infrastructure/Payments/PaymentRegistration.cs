using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TiemChung.Infrastructure.Payments;

/// <summary>Đăng ký cổng thanh toán trực tuyến (module Đặt lịch & thanh toán).</summary>
public static class PaymentRegistration
{
    public static IServiceCollection AddThanhToan(this IServiceCollection services, IConfiguration config) => services;
}
