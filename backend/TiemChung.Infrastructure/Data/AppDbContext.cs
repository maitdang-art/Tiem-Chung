using Microsoft.EntityFrameworkCore;
using TiemChung.Domain.Entities;
using TiemChung.Infrastructure.Data.MaKhoa;

namespace TiemChung.Infrastructure.Data;

public partial class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Mọi DbContext (ứng dụng, migration, test) đều tự sinh mã khóa chính có ý nghĩa khi lưu.</summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.AddInterceptors(SinhMaKhoaChinhInterceptor.Instance);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CauHinhTuErd(modelBuilder);
        BoDemMa.CauHinh(modelBuilder);

        // Khóa chính đơn kiểu chuỗi: gán mã tạm khi thêm, interceptor thay bằng mã thật trước khi lưu
        foreach (var bang in modelBuilder.Model.GetEntityTypes().Where(t => t.ClrType != typeof(BoDemMa)))
        {
            var khoa = bang.FindPrimaryKey()!.Properties;
            if (khoa.Count == 1 && khoa[0].ClrType == typeof(string))
                modelBuilder.Entity(bang.ClrType).Property(khoa[0].Name).ValueGeneratedOnAdd().HasValueGenerator<MaTam>();
        }

        // Ràng buộc nghiệp vụ không thể hiện được trên ERD
        modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.SoDienThoai).IsUnique();
        modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<VaiTro>().HasIndex(x => x.TenVaiTro).IsUnique();
        modelBuilder.Entity<PhieuDangKy>().HasIndex(x => x.SoDon).IsUnique();
        modelBuilder.Entity<RefreshToken>().HasIndex(x => x.Token).IsUnique();
        modelBuilder.Entity<HoaDon>().HasIndex(x => x.SoHoaDon).IsUnique();
        modelBuilder.Entity<KhungGio>().HasIndex(x => new { x.MaCoSo, x.Ngay });
        modelBuilder.Entity<ThongBao>().HasIndex(x => new { x.MaNguoiNhan, x.DaDoc });
        modelBuilder.Entity<LichSuTiem>().HasIndex(x => new { x.MaHoSo, x.MaVaccine });
        modelBuilder.Entity<TinNhan>().HasIndex(x => new { x.MaCuocTroChuyen, x.ThoiGianGui });
        // Mỗi phiếu chỉ gắn với khung giờ (dịch vụ) HOẶC đợt tiêm (TCMR)
        modelBuilder.Entity<PhieuDangKy>().ToTable(t => t.HasCheckConstraint(
            "CK_PhieuDangKy_KhungGio_Dot", "(\"maKhungGio\" IS NULL) <> (\"maDot\" IS NULL)"));
    }
}
