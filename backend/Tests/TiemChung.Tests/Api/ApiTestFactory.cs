using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Dtos.Auth.Responses;
using TiemChung.Infrastructure.Data;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Api;

/// <summary>Chạy toàn bộ API (middleware, JWT, controller) trên một CSDL test riêng đã migrate + seed.</summary>
public class ApiTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _connectionString = new TestDatabase().ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.UseSetting("Database:TuDongMigrate", "true");
        builder.UseSetting("Seed:MatKhauMacDinh", TestDatabase.MatKhauMau);
        builder.UseSetting("Jwt:Secret", new string('t', 48));
        builder.UseSetting("Storage:ThuMucGoc", Path.Combine(Path.GetTempPath(), "tiemchung-test-uploads"));
    }

    /// <summary>HttpClient đã đăng nhập bằng tài khoản mẫu (số điện thoại).</summary>
    public async Task<HttpClient> ClientDaDangNhapAsync(string soDienThoai)
    {
        var client = CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/dang-nhap", new DangNhapRequest(soDienThoai, TestDatabase.MatKhauMau));
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<ApiResponse<TokenResponse>>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Data!.AccessToken);
        return client;
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public new async Task DisposeAsync()
    {
        using (var scope = Services.CreateScope())
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
        NpgsqlConnection.ClearAllPools();
        await base.DisposeAsync();
    }
}
