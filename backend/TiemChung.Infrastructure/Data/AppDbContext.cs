using Microsoft.EntityFrameworkCore;
using TiemChung.Domain.Entities;

namespace TiemChung.Infrastructure.Data;

public partial class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CauHinhTuErd(modelBuilder);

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
