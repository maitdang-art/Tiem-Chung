using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TiemChung.Infrastructure.Data;
using TiemChung.Infrastructure.Data.Seed;
using Xunit;

namespace TiemChung.Tests.Infrastructure;

/// <summary>
/// CSDL PostgreSQL thật, riêng cho mỗi lớp test (tạo khi bắt đầu, xóa khi xong) và đã có dữ liệu mẫu.
/// Cần container Postgres đang chạy: <c>docker compose up -d db</c>.
/// Đổi máy chủ bằng biến môi trường TIEMCHUNG_TEST_DB.
/// </summary>
public class TestDatabase : IAsyncLifetime
{
    public const string MatKhauMau = "MatKhauTest@1";

    private static readonly string MayChu = Environment.GetEnvironmentVariable("TIEMCHUNG_TEST_DB")
        ?? "Host=localhost;Port=5433;Username=tiemchung;Password=tiemchung_dev";

    public string ConnectionString { get; } =
        $"{MayChu};Database=tiemchung_test_{Guid.NewGuid():N};Include Error Detail=true";

    public static IConfiguration Config { get; } = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Seed:MatKhauMacDinh"] = MatKhauMau })
        .Build();

    public AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureCreatedAsync();
        await DataSeeder.SeedAsync(db, Config);
    }

    public async Task DisposeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
        NpgsqlConnection.ClearAllPools();
    }
}
