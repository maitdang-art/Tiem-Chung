using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TiemChung.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Đăng ký theo quy ước: mọi class <c>XxxService</c> trong namespace <c>TiemChung.Application.Services</c>
    /// có interface <c>IXxxService</c> được đăng ký Scoped. Thêm service mới không cần sửa file này.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var types = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && t.Namespace?.StartsWith("TiemChung.Application.Services") == true);

        foreach (var impl in types)
        {
            var iface = impl.GetInterfaces().FirstOrDefault(i => i.Name == "I" + impl.Name);
            if (iface != null) services.AddScoped(iface, impl);
        }
        return services;
    }
}
