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
        // Số định danh cá nhân không trùng giữa các hồ sơ (bỏ qua hồ sơ chưa có, ví dụ trẻ sơ sinh)
        modelBuilder.Entity<HoSoBenhNhan>().HasIndex(x => x.SoDinhDanh).IsUnique().HasFilter("\"soDinhDanh\" IS NOT NULL");
        modelBuilder.Entity<HoSoBenhNhan>().HasIndex(x => x.MaLienKet).IsUnique().HasFilter("\"maLienKet\" IS NOT NULL");
        // Mỗi phiếu chỉ một hóa đơn (hai thu ngân bấm cùng lúc không tạo hai hóa đơn)
        modelBuilder.Entity<HoaDon>().HasIndex(x => x.MaPhieu).IsUnique();
        // Mỗi hồ sơ chỉ được mời 1 lần cho 1 đợt (tác vụ tự mời chạy lặp lại không gửi trùng)
        modelBuilder.Entity<MoiTiem>().HasIndex(x => new { x.MaDot, x.MaHoSo }).IsUnique();
        // Tra một số lô (mẻ sản xuất) trên mọi cơ sở
        modelBuilder.Entity<LoVaccine>().HasIndex(x => new { x.MaVaccine, x.SoLo });
        modelBuilder.Entity<RefreshToken>().HasIndex(x => x.Token).IsUnique();
        modelBuilder.Entity<HoaDon>().HasIndex(x => x.SoHoaDon).IsUnique();
        modelBuilder.Entity<KhungGio>().HasIndex(x => new { x.MaCoSo, x.Ngay });
        modelBuilder.Entity<ThongBao>().HasIndex(x => new { x.MaNguoiNhan, x.DaDoc });
        // Tác vụ gửi email lấy theo trạng thái + ưu tiên
        modelBuilder.Entity<NhatKyEmail>().HasIndex(x => new { x.TrangThai, x.UuTien });
        modelBuilder.Entity<LichSuTiem>().HasIndex(x => new { x.MaHoSo, x.MaVaccine });
        modelBuilder.Entity<TinNhan>().HasIndex(x => new { x.MaCuocTroChuyen, x.ThoiGianGui });
        // Mỗi phiếu chỉ gắn với khung giờ (dịch vụ) HOẶC đợt tiêm (TCMR)
        modelBuilder.Entity<PhieuDangKy>().ToTable(t => t.HasCheckConstraint(
            "CK_PhieuDangKy_KhungGio_Dot", "(\"maKhungGio\" IS NULL) <> (\"maDot\" IS NULL)"));
    }
}
