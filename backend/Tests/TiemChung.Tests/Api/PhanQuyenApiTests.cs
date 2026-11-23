using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using TiemChung.Api.Controllers.Api;
using Xunit;

namespace TiemChung.Tests.Api;

/// <summary>
/// Mặc định mọi endpoint phải đăng nhập (FallbackPolicy); endpoint công khai phải ghi rõ [AllowAnonymous].
/// Các test này giữ cho quy tắc không bị phá khi thêm controller mới.
/// </summary>
public class PhanQuyenApiTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    private static bool CoKhaiBaoQuyen(MemberInfo m) =>
        m.GetCustomAttributes<AuthorizeAttribute>(inherit: true).Any() || m.GetCustomAttributes<AllowAnonymousAttribute>(inherit: true).Any();

    [Fact]
    public void MoiAction_DeuKhaiBaoRoQuyenTruyCap()
    {
        var thieu = typeof(AuthController).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any())
                .Where(m => !CoKhaiBaoQuyen(t) && !CoKhaiBaoQuyen(m))
                .Select(m => $"{t.Name}.{m.Name}"))
            .ToList();

        Assert.True(thieu.Count == 0, "Thiếu [Authorize]/[AllowAnonymous]: " + string.Join(", ", thieu));
    }

    [Theory]
    [InlineData("/api/vaccine")]
    [InlineData("/api/co-so")]
    [InlineData("/api/danh-muc/nhom-benh")]
    [InlineData("/api/phuong-xa")]
    [InlineData("/api/trang-chu")]
    public async Task ChuaDangNhap_GoiApiCongKhai_Tra200(string url)
    {
        var res = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/toi")]
    [InlineData("/api/thong-bao")]
    [InlineData("/api/quan-tri/vaccine")]
    public async Task ChuaDangNhap_GoiApiCanDangNhap_Tra401(string url)
    {
        var res = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}
