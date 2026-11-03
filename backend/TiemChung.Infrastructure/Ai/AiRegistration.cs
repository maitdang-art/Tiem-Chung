using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TiemChung.Infrastructure.Ai;

/// <summary>Đăng ký nhà cung cấp AI và kho tri thức RAG (module Chat & AI).</summary>
public static class AiRegistration
{
    public static IServiceCollection AddAi(this IServiceCollection services, IConfiguration config) => services;
}
