using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;
using Serilog;
using TiemChung.Api.Common.Extensions;
using TiemChung.Api.Common.Middlewares;
using TiemChung.Api.Hubs;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Application;
using TiemChung.Domain.Constants;
using TiemChung.Infrastructure.Data.Seed;
using TiemChung.Infrastructure.Data;
using TiemChung.Infrastructure.Storage;
using TiemChung.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

builder.Services
    .AddApiControllers()
    .AddJwtAuthentication(builder.Configuration)
    .AddFrontendCors(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddBackgroundJobs(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous(); // tài liệu API: /scalar
}

if (app.Configuration.GetValue("Database:TuDongMigrate", app.Environment.IsDevelopment()))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db, app.Configuration);

    // Kho tri thức AI còn trống thì nạp sẵn tài liệu mẫu để chatbot trả lời được ngay
    if (!await db.TaiLieuAi.AnyAsync())
    {
        var maQuanTri = await db.TaiKhoan.Where(t => t.VaiTro.TenVaiTro == VaiTros.QuanTriVien)
            .Select(t => t.MaTaiKhoan).FirstAsync();
        await scope.ServiceProvider.GetRequiredService<ITaiLieuAiService>().NapTaiLieuMauAsync(maQuanTri);
    }
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseSerilogRequestLogging();
app.UseCors();

// File tải lên (ảnh vaccine, tài liệu AI) phục vụ tại /uploads
var uploads = Path.GetFullPath(app.Configuration[$"{StorageOptions.Section}:ThuMucGoc"] ?? "uploads");
Directory.CreateDirectory(uploads);
app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(uploads), RequestPath = "/uploads" });

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<AppHub>("/hubs/app");

app.Run();

/// <summary>Cho phép WebApplicationFactory dùng trong integration test.</summary>
public partial class Program;
