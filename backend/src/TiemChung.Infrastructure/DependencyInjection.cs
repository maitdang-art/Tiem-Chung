using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Options;
using TiemChung.Infrastructure.Ai;
using TiemChung.Infrastructure.Data;
using TiemChung.Infrastructure.Email;
using TiemChung.Infrastructure.Payments;
using TiemChung.Infrastructure.Security;
using TiemChung.Infrastructure.Storage;

namespace TiemChung.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.Configure<JwtOptions>(config.GetSection(JwtOptions.Section));
        services.Configure<SmtpOptions>(config.GetSection(SmtpOptions.Section));
        services.Configure<StorageOptions>(config.GetSection(StorageOptions.Section));

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IEmailSender, EmailSender>();
        services.AddSingleton<ITinHieuGuiEmail, TinHieuGuiEmail>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        // Mỗi module tự đăng ký trong file riêng để tránh sửa chung một chỗ
        services.AddThanhToan(config);
        services.AddAi(config);
        return services;
    }
}
