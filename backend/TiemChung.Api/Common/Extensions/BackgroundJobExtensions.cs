namespace TiemChung.Api.Common.Extensions;

/// <summary>Đăng ký các tác vụ chạy nền (nhắc lịch tiêm, mời tiêm TCMR…) – module TCMR & thông báo.</summary>
public static class BackgroundJobExtensions
{
    public static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration config) => services;
}
