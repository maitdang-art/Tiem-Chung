using Anthropic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Ai;

/// <summary>Đăng ký nhà cung cấp AI và kho tri thức RAG (module Chat & AI).</summary>
public static class AiRegistration
{
    public static IServiceCollection AddAi(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(AiOptions.Section);
        services.Configure<AiOptions>(section);
        var options = section.Get<AiOptions>() ?? new AiOptions();

        services.AddSingleton<BoNhoChiMucTriThuc>();
        services.AddSingleton<IKhoTaiLieuMau, KhoTaiLieuMau>();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            // Chưa có khóa: vẫn chạy được, trả lời từ tài liệu + Rule Engine
            services.AddSingleton<IAiChatProvider, OfflineAiChatProvider>();
            return services;
        }

        services.AddSingleton(_ =>
        {
            var client = new AnthropicClient
            {
                ApiKey = options.ApiKey,
                Timeout = TimeSpan.FromSeconds(options.TimeoutGiay),
                MaxRetries = options.MaxRetries,
            };
            return string.IsNullOrWhiteSpace(options.BaseUrl) ? client : client.WithOptions(o => o with { BaseUrl = options.BaseUrl });
        });
        services.AddSingleton<IAiChatProvider, AnthropicAiChatProvider>();
        return services;
    }
}
