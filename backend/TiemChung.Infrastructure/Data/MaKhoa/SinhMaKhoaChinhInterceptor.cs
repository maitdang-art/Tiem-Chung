using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using TiemChung.Domain.Entities;

namespace TiemChung.Infrastructure.Data.MaKhoa;

/// <summary>
/// Mã tạm EF gán cho khóa chính ngay khi bản ghi được thêm (để theo dõi được bản ghi và nối khóa ngoại),
/// sẽ được <see cref="SinhMaKhoaChinhInterceptor"/> thay bằng mã thật trước khi lưu.
/// </summary>
public sealed class MaTam : ValueGenerator<string>
{
    private const string TienTo = "~TAM-";

    public override bool GeneratesTemporaryValues => true;
    public override string Next(EntityEntry entry) => TienTo + Guid.NewGuid().ToString("N");
    public static bool La(string ma) => ma.StartsWith(TienTo, StringComparison.Ordinal);
}

/// <summary>
/// Trước mỗi lần SaveChanges: sinh mã khóa chính có ý nghĩa cho các bản ghi mới (theo <see cref="QuyTacMaKhoaChinh"/>),
/// bảng cha trước bảng con; EF tự cập nhật khóa ngoại của bản ghi con theo mã mới.
/// Mã do service gán sẵn (vd. dữ liệu mẫu) được giữ nguyên.
/// </summary>
public sealed class SinhMaKhoaChinhInterceptor : SaveChangesInterceptor
{
    public static readonly SinhMaKhoaChinhInterceptor Instance = new();

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } db) await SinhMaAsync(db, cancellationToken);
        return result;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is { } db) SinhMaAsync(db, CancellationToken.None).GetAwaiter().GetResult();
        return result;
    }

    private static async Task SinhMaAsync(DbContext db, CancellationToken ct)
    {
        db.ChangeTracker.DetectChanges();
        var quyTac = new QuyTacMaKhoaChinh(db, ct);

        foreach (var loai in QuyTacMaKhoaChinh.ThuTu)
        {
            var canSinh = db.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added && e.Metadata.ClrType == loai)
                .Select(e => (Entry: e, Khoa: e.Property(e.Metadata.FindPrimaryKey()!.Properties[0].Name)))
                .Where(x => x.Khoa.CurrentValue is not string ma || MaTam.La(ma))
                .ToList();

            foreach (var (entry, khoa) in canSinh)
            {
                khoa.CurrentValue = await quyTac.SinhAsync(entry);
                khoa.IsTemporary = false;
                DongBoMaHienThi(entry);
            }
        }
    }

    /// <summary>Số đơn / số hóa đơn in cho người dân chính là mã khóa chính.</summary>
    private static void DongBoMaHienThi(EntityEntry entry)
    {
        switch (entry.Entity)
        {
            case PhieuDangKy p: p.SoDon = p.MaPhieu; break;
            case HoaDon h: h.SoHoaDon = h.MaHoaDon; break;
        }
    }
}
