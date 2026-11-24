using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Domain.Entities;

namespace TiemChung.Infrastructure.Data;

// Sinh tự động từ ERD – không sửa tay. Cấu hình thêm viết ở AppDbContext.cs
public partial class AppDbContext : IAppDbContext
{
    public DbSet<CauHinhAi> CauHinhAi => Set<CauHinhAi>();
    public DbSet<ChiTietPhieuDangKy> ChiTietPhieuDangKy => Set<ChiTietPhieuDangKy>();
    public DbSet<ChuongTrinhTiemChung> ChuongTrinhTiemChung => Set<ChuongTrinhTiemChung>();
    public DbSet<CoSoYTe> CoSoYTe => Set<CoSoYTe>();
    public DbSet<CuocTroChuyen> CuocTroChuyen => Set<CuocTroChuyen>();
    public DbSet<DanhSachDangKy> DanhSachDangKy => Set<DanhSachDangKy>();
    public DbSet<DotTiemChung> DotTiemChung => Set<DotTiemChung>();
    public DbSet<DotTiemPhuongXa> DotTiemPhuongXa => Set<DotTiemPhuongXa>();
    public DbSet<DotTiemVaccine> DotTiemVaccine => Set<DotTiemVaccine>();
    public DbSet<HangSanXuat> HangSanXuat => Set<HangSanXuat>();
    public DbSet<HoSoBenhNhan> HoSoBenhNhan => Set<HoSoBenhNhan>();
    public DbSet<HoaDon> HoaDon => Set<HoaDon>();
    public DbSet<KetQuaGoiYLich> KetQuaGoiYLich => Set<KetQuaGoiYLich>();
    public DbSet<KhamSangLoc> KhamSangLoc => Set<KhamSangLoc>();
    public DbSet<KhungGio> KhungGio => Set<KhungGio>();
    public DbSet<LichSuTiem> LichSuTiem => Set<LichSuTiem>();
    public DbSet<LichTiemChuongTrinh> LichTiemChuongTrinh => Set<LichTiemChuongTrinh>();
    public DbSet<LoVaccine> LoVaccine => Set<LoVaccine>();
    public DbSet<MoiTiem> MoiTiem => Set<MoiTiem>();
    public DbSet<NhatKyEmail> NhatKyEmail => Set<NhatKyEmail>();
    public DbSet<NhomBenh> NhomBenh => Set<NhomBenh>();
    public DbSet<PhacDoTiem> PhacDoTiem => Set<PhacDoTiem>();
    public DbSet<PhieuDangKy> PhieuDangKy => Set<PhieuDangKy>();
    public DbSet<PhuongXa> PhuongXa => Set<PhuongXa>();
    public DbSet<RefreshToken> RefreshToken => Set<RefreshToken>();
    public DbSet<TaiKhoan> TaiKhoan => Set<TaiKhoan>();
    public DbSet<TaiLieuAi> TaiLieuAi => Set<TaiLieuAi>();
    public DbSet<ThanhToan> ThanhToan => Set<ThanhToan>();
    public DbSet<TheoDoiSauTiem> TheoDoiSauTiem => Set<TheoDoiSauTiem>();
    public DbSet<ThongBao> ThongBao => Set<ThongBao>();
    public DbSet<TinNhan> TinNhan => Set<TinNhan>();
    public DbSet<Vaccine> Vaccine => Set<Vaccine>();
    public DbSet<VaccineNhomBenh> VaccineNhomBenh => Set<VaccineNhomBenh>();
    public DbSet<VaiTro> VaiTro => Set<VaiTro>();
    public DbSet<XacThucOtp> XacThucOtp => Set<XacThucOtp>();

    private static void CauHinhTuErd(ModelBuilder mb)
    {
        mb.Entity<CauHinhAi>(b =>
        {
            b.ToTable("CauHinhAi");
            b.HasKey(x => x.MaCauHinh);
            b.Property(x => x.MaCauHinh).HasColumnName("maCauHinh").HasMaxLength(50);
            b.Property(x => x.MaNguoiCapNhat).HasColumnName("maNguoiCapNhat").HasMaxLength(50);
            b.Property(x => x.TenCauHinh).HasColumnName("tenCauHinh").HasMaxLength(100);
            b.Property(x => x.MoHinhAi).HasColumnName("moHinhAi").HasMaxLength(100);
            b.Property(x => x.PromptHeThong).HasColumnName("promptHeThong").HasColumnType("text");
            b.Property(x => x.NhietDo).HasColumnName("nhietDo").HasPrecision(3, 2);
            b.Property(x => x.DangSuDung).HasColumnName("dangSuDung");
            b.Property(x => x.NgayCapNhat).HasColumnName("ngayCapNhat");
            b.HasOne(x => x.NguoiCapNhat).WithMany(p => p.DsCauHinhAi).HasForeignKey(x => x.MaNguoiCapNhat).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<ChiTietPhieuDangKy>(b =>
        {
            b.ToTable("ChiTietPhieuDangKy");
            b.HasKey(x => x.MaChiTiet);
            b.Property(x => x.MaChiTiet).HasColumnName("maChiTiet").HasMaxLength(50);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MuiThu).HasColumnName("muiThu");
            b.Property(x => x.DonGia).HasColumnName("donGia").HasPrecision(12, 2);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.HasOne(x => x.Phieu).WithMany(p => p.DsChiTietPhieuDangKy).HasForeignKey(x => x.MaPhieu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsChiTietPhieuDangKy).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<ChuongTrinhTiemChung>(b =>
        {
            b.ToTable("ChuongTrinhTiemChung");
            b.HasKey(x => x.MaChuongTrinh);
            b.Property(x => x.MaChuongTrinh).HasColumnName("maChuongTrinh").HasMaxLength(50);
            b.Property(x => x.TenChuongTrinh).HasColumnName("tenChuongTrinh").HasMaxLength(200);
            b.Property(x => x.LoaiChuongTrinh).HasColumnName("loaiChuongTrinh").HasMaxLength(20);
            b.Property(x => x.MienPhi).HasColumnName("mienPhi");
            b.Property(x => x.DoTuoiTuThang).HasColumnName("doTuoiTuThang");
            b.Property(x => x.DoTuoiDenThang).HasColumnName("doTuoiDenThang");
            b.Property(x => x.CoQuanBanHanh).HasColumnName("coQuanBanHanh").HasMaxLength(200);
            b.Property(x => x.MoTa).HasColumnName("moTa").HasColumnType("text");
            b.Property(x => x.TrangThai).HasColumnName("trangThai");
        });
        mb.Entity<CoSoYTe>(b =>
        {
            b.ToTable("CoSoYTe");
            b.HasKey(x => x.MaCoSo);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.TenCoSo).HasColumnName("tenCoSo").HasMaxLength(200);
            b.Property(x => x.DiaChi).HasColumnName("diaChi").HasMaxLength(255);
            b.Property(x => x.MaPhuongXa).HasColumnName("maPhuongXa").HasMaxLength(10);
            b.Property(x => x.SoDienThoai).HasColumnName("soDienThoai").HasMaxLength(15);
            b.Property(x => x.GioLamViec).HasColumnName("gioLamViec").HasMaxLength(100);
            b.Property(x => x.TrangThai).HasColumnName("trangThai");
            b.HasOne(x => x.PhuongXa).WithMany(p => p.DsCoSoYTe).HasForeignKey(x => x.MaPhuongXa).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<CuocTroChuyen>(b =>
        {
            b.ToTable("CuocTroChuyen");
            b.HasKey(x => x.MaCuocTroChuyen);
            b.Property(x => x.MaCuocTroChuyen).HasColumnName("maCuocTroChuyen").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaNhanVien).HasColumnName("maNhanVien").HasMaxLength(50);
            b.Property(x => x.MaPhienKhach).HasColumnName("maPhienKhach").HasMaxLength(100);
            b.Property(x => x.CheDo).HasColumnName("cheDo").HasMaxLength(20);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.Property(x => x.ThoiGianChuyenNhanVien).HasColumnName("thoiGianChuyenNhanVien");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.NgayCapNhat).HasColumnName("ngayCapNhat");
            b.HasOne(x => x.TaiKhoan).WithMany().HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.HoSo).WithMany(p => p.DsCuocTroChuyen).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.MaNhanVien).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<DanhSachDangKy>(b =>
        {
            b.ToTable("DanhSachDangKy");
            b.HasKey(x => new { x.MaHoSo, x.MaVaccine });
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.NgayThem).HasColumnName("ngayThem");
            b.HasOne(x => x.HoSo).WithMany(p => p.DsDanhSachDangKy).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsDanhSachDangKy).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.TaiKhoan).WithMany(p => p.DsDanhSachDangKy).HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<DotTiemChung>(b =>
        {
            b.ToTable("DotTiemChung");
            b.HasKey(x => x.MaDot);
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.MaChuongTrinh).HasColumnName("maChuongTrinh").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.MaNguoiTao).HasColumnName("maNguoiTao").HasMaxLength(50);
            b.Property(x => x.TenDot).HasColumnName("tenDot").HasMaxLength(200);
            b.Property(x => x.NgayBatDau).HasColumnName("ngayBatDau");
            b.Property(x => x.NgayKetThuc).HasColumnName("ngayKetThuc");
            b.Property(x => x.GioBatDau).HasColumnName("gioBatDau");
            b.Property(x => x.GioKetThuc).HasColumnName("gioKetThuc");
            b.Property(x => x.DoTuoiTuThang).HasColumnName("doTuoiTuThang");
            b.Property(x => x.DoTuoiDenThang).HasColumnName("doTuoiDenThang");
            b.Property(x => x.SoLuongToiDa).HasColumnName("soLuongToiDa");
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.HasOne(x => x.ChuongTrinh).WithMany(p => p.DsDotTiemChung).HasForeignKey(x => x.MaChuongTrinh).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CoSo).WithMany(p => p.DsDotTiemChung).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiTao).WithMany(p => p.DsDotTiemChung).HasForeignKey(x => x.MaNguoiTao).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<DotTiemPhuongXa>(b =>
        {
            b.ToTable("DotTiemPhuongXa");
            b.HasKey(x => new { x.MaDot, x.MaPhuongXa });
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.MaPhuongXa).HasColumnName("maPhuongXa").HasMaxLength(10);
            b.HasOne(x => x.Dot).WithMany(p => p.DsDotTiemPhuongXa).HasForeignKey(x => x.MaDot).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.PhuongXa).WithMany(p => p.DsDotTiemPhuongXa).HasForeignKey(x => x.MaPhuongXa).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<DotTiemVaccine>(b =>
        {
            b.ToTable("DotTiemVaccine");
            b.HasKey(x => new { x.MaDot, x.MaVaccine });
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.SoLuongCap).HasColumnName("soLuongCap");
            b.HasOne(x => x.Dot).WithMany(p => p.DsDotTiemVaccine).HasForeignKey(x => x.MaDot).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsDotTiemVaccine).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<HangSanXuat>(b =>
        {
            b.ToTable("HangSanXuat");
            b.HasKey(x => x.MaHang);
            b.Property(x => x.MaHang).HasColumnName("maHang").HasMaxLength(50);
            b.Property(x => x.TenHang).HasColumnName("tenHang").HasMaxLength(200);
            b.Property(x => x.QuocGia).HasColumnName("quocGia").HasMaxLength(100);
        });
        mb.Entity<HoSoBenhNhan>(b =>
        {
            b.ToTable("HoSoBenhNhan");
            b.HasKey(x => x.MaHoSo);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.HoTen).HasColumnName("hoTen").HasMaxLength(100);
            b.Property(x => x.NgaySinh).HasColumnName("ngaySinh");
            b.Property(x => x.GioiTinh).HasColumnName("gioiTinh").HasMaxLength(10);
            b.Property(x => x.SoDinhDanh).HasColumnName("soDinhDanh").HasMaxLength(12);
            b.Property(x => x.HoTenNguoiLienHe).HasColumnName("hoTenNguoiLienHe").HasMaxLength(100);
            b.Property(x => x.SdtNguoiLienHe).HasColumnName("sdtNguoiLienHe").HasMaxLength(15);
            b.Property(x => x.QuanHe).HasColumnName("quanHe").HasMaxLength(50);
            b.Property(x => x.MaPhuongXa).HasColumnName("maPhuongXa").HasMaxLength(10);
            b.Property(x => x.DiaChi).HasColumnName("diaChi").HasMaxLength(255);
            b.Property(x => x.TienSuBenh).HasColumnName("tienSuBenh").HasColumnType("text");
            b.Property(x => x.DiUng).HasColumnName("diUng").HasColumnType("text");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.MaLienKet).HasColumnName("maLienKet").HasMaxLength(12);
            b.HasOne(x => x.TaiKhoan).WithMany(p => p.DsHoSoBenhNhan).HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.PhuongXa).WithMany(p => p.DsHoSoBenhNhan).HasForeignKey(x => x.MaPhuongXa).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<HoaDon>(b =>
        {
            b.ToTable("HoaDon");
            b.HasKey(x => x.MaHoaDon);
            b.Property(x => x.MaHoaDon).HasColumnName("maHoaDon").HasMaxLength(50);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaNguoiLap).HasColumnName("maNguoiLap").HasMaxLength(50);
            b.Property(x => x.SoHoaDon).HasColumnName("soHoaDon").HasMaxLength(20);
            b.Property(x => x.TongTienTruocThue).HasColumnName("tongTienTruocThue").HasPrecision(12, 2);
            b.Property(x => x.ThueSuat).HasColumnName("thueSuat").HasPrecision(4, 2);
            b.Property(x => x.TienThue).HasColumnName("tienThue").HasPrecision(12, 2);
            b.Property(x => x.TongThanhToan).HasColumnName("tongThanhToan").HasPrecision(12, 2);
            b.Property(x => x.NgayLap).HasColumnName("ngayLap");
            b.HasOne(x => x.Phieu).WithOne().HasForeignKey<HoaDon>(x => x.MaPhieu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiLap).WithMany(p => p.DsHoaDon).HasForeignKey(x => x.MaNguoiLap).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<KetQuaGoiYLich>(b =>
        {
            b.ToTable("KetQuaGoiYLich");
            b.HasKey(x => x.MaGoiY);
            b.Property(x => x.MaGoiY).HasColumnName("maGoiY").HasMaxLength(50);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaCuocTroChuyen).HasColumnName("maCuocTroChuyen").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MuiThu).HasColumnName("muiThu");
            b.Property(x => x.NgayGoiY).HasColumnName("ngayGoiY");
            b.Property(x => x.GiaiThichAi).HasColumnName("giaiThichAi").HasColumnType("text");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.HasOne(x => x.HoSo).WithMany(p => p.DsKetQuaGoiYLich).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CuocTroChuyen).WithMany(p => p.DsKetQuaGoiYLich).HasForeignKey(x => x.MaCuocTroChuyen).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsKetQuaGoiYLich).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<KhamSangLoc>(b =>
        {
            b.ToTable("KhamSangLoc");
            b.HasKey(x => x.MaKham);
            b.Property(x => x.MaKham).HasColumnName("maKham").HasMaxLength(50);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaBacSi).HasColumnName("maBacSi").HasMaxLength(50);
            b.Property(x => x.CanNang).HasColumnName("canNang").HasPrecision(5, 2);
            b.Property(x => x.NhietDo).HasColumnName("nhietDo").HasPrecision(4, 1);
            b.Property(x => x.HuyetAp).HasColumnName("huyetAp").HasMaxLength(20);
            b.Property(x => x.NhipTim).HasColumnName("nhipTim");
            b.Property(x => x.KetQuaKham).HasColumnName("ketQuaKham").HasColumnType("text");
            b.Property(x => x.KetLuan).HasColumnName("ketLuan").HasMaxLength(30);
            b.Property(x => x.CamKetTiem).HasColumnName("camKetTiem");
            b.Property(x => x.ThoiGianKham).HasColumnName("thoiGianKham");
            b.HasOne(x => x.Phieu).WithMany(p => p.DsKhamSangLoc).HasForeignKey(x => x.MaPhieu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.BacSi).WithMany(p => p.DsKhamSangLoc).HasForeignKey(x => x.MaBacSi).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<KhungGio>(b =>
        {
            b.ToTable("KhungGio");
            b.HasKey(x => x.MaKhungGio);
            b.Property(x => x.MaKhungGio).HasColumnName("maKhungGio").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.Ngay).HasColumnName("ngay");
            b.Property(x => x.GioBatDau).HasColumnName("gioBatDau");
            b.Property(x => x.GioKetThuc).HasColumnName("gioKetThuc");
            b.Property(x => x.SoLuongToiDa).HasColumnName("soLuongToiDa");
            b.Property(x => x.SoLuongDaDat).HasColumnName("soLuongDaDat");
            b.HasOne(x => x.CoSo).WithMany(p => p.DsKhungGio).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<LichSuTiem>(b =>
        {
            b.ToTable("LichSuTiem");
            b.HasKey(x => x.MaLichSu);
            b.Property(x => x.MaLichSu).HasColumnName("maLichSu").HasMaxLength(50);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaChiTiet).HasColumnName("maChiTiet").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MaLo).HasColumnName("maLo").HasMaxLength(50);
            b.Property(x => x.MaDieuDuong).HasColumnName("maDieuDuong").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.MuiThu).HasColumnName("muiThu");
            b.Property(x => x.NgayTiem).HasColumnName("ngayTiem");
            b.Property(x => x.ViTriTiem).HasColumnName("viTriTiem").HasMaxLength(50);
            b.Property(x => x.NgayHenMuiTiep).HasColumnName("ngayHenMuiTiep");
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.HasOne(x => x.HoSo).WithMany(p => p.DsLichSuTiem).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ChiTiet).WithOne().HasForeignKey<LichSuTiem>(x => x.MaChiTiet).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsLichSuTiem).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Lo).WithMany(p => p.DsLichSuTiem).HasForeignKey(x => x.MaLo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.DieuDuong).WithMany(p => p.DsLichSuTiem).HasForeignKey(x => x.MaDieuDuong).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CoSo).WithMany(p => p.DsLichSuTiem).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<LichTiemChuongTrinh>(b =>
        {
            b.ToTable("LichTiemChuongTrinh");
            b.HasKey(x => x.MaLichCt);
            b.Property(x => x.MaLichCt).HasColumnName("maLichCt").HasMaxLength(50);
            b.Property(x => x.MaChuongTrinh).HasColumnName("maChuongTrinh").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MuiThu).HasColumnName("muiThu");
            b.Property(x => x.DoTuoiThang).HasColumnName("doTuoiThang");
            b.Property(x => x.BatBuoc).HasColumnName("batBuoc");
            b.Property(x => x.GhiChu).HasColumnName("ghiChu").HasColumnType("text");
            b.HasOne(x => x.ChuongTrinh).WithMany(p => p.DsLichTiemChuongTrinh).HasForeignKey(x => x.MaChuongTrinh).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsLichTiemChuongTrinh).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<LoVaccine>(b =>
        {
            b.ToTable("LoVaccine");
            b.HasKey(x => x.MaLo);
            b.Property(x => x.MaLo).HasColumnName("maLo").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.SoLo).HasColumnName("soLo").HasMaxLength(50);
            b.Property(x => x.NgaySanXuat).HasColumnName("ngaySanXuat");
            b.Property(x => x.HanSuDung).HasColumnName("hanSuDung");
            b.Property(x => x.NgayNhap).HasColumnName("ngayNhap");
            b.Property(x => x.NguonCap).HasColumnName("nguonCap").HasMaxLength(30);
            b.Property(x => x.SoLuongNhap).HasColumnName("soLuongNhap");
            b.Property(x => x.SoLuongTon).HasColumnName("soLuongTon");
            b.Property(x => x.DonViTinh).HasColumnName("donViTinh").HasMaxLength(20);
            b.Property(x => x.SoLieuMoiDonVi).HasColumnName("soLieuMoiDonVi");
            b.Property(x => x.SoLieuHuy).HasColumnName("soLieuHuy");
            b.Property(x => x.LyDoHuy).HasColumnName("lyDoHuy").HasColumnType("text");
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsLoVaccine).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CoSo).WithMany(p => p.DsLoVaccine).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<MoiTiem>(b =>
        {
            b.ToTable("MoiTiem");
            b.HasKey(x => x.MaMoiTiem);
            b.Property(x => x.MaMoiTiem).HasColumnName("maMoiTiem").HasMaxLength(50);
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaNguoiThucHien).HasColumnName("maNguoiThucHien").HasMaxLength(50);
            b.Property(x => x.Kenh).HasColumnName("kenh").HasMaxLength(20);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.Property(x => x.TuDong).HasColumnName("tuDong");
            b.Property(x => x.ThoiGian).HasColumnName("thoiGian");
            b.Property(x => x.GhiChu).HasColumnName("ghiChu").HasMaxLength(255);
            b.HasOne(x => x.Dot).WithMany(p => p.DsMoiTiem).HasForeignKey(x => x.MaDot).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.HoSo).WithMany(p => p.DsMoiTiem).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiThucHien).WithMany(p => p.DsMoiTiem).HasForeignKey(x => x.MaNguoiThucHien).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<NhatKyEmail>(b =>
        {
            b.ToTable("NhatKyEmail");
            b.HasKey(x => x.MaEmail);
            b.Property(x => x.MaEmail).HasColumnName("maEmail").HasMaxLength(50);
            b.Property(x => x.MaThongBao).HasColumnName("maThongBao").HasMaxLength(50);
            b.Property(x => x.NguoiNhan).HasColumnName("nguoiNhan").HasMaxLength(100);
            b.Property(x => x.TieuDe).HasColumnName("tieuDe").HasMaxLength(200);
            b.Property(x => x.NoiDung).HasColumnName("noiDung").HasColumnType("text");
            b.Property(x => x.LoaiEmail).HasColumnName("loaiEmail").HasMaxLength(30);
            b.Property(x => x.UuTien).HasColumnName("uuTien");
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(20);
            b.Property(x => x.SoLanThu).HasColumnName("soLanThu");
            b.Property(x => x.LoiGanNhat).HasColumnName("loiGanNhat").HasColumnType("text");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.LanThuCuoi).HasColumnName("lanThuCuoi");
            b.Property(x => x.NgayGui).HasColumnName("ngayGui");
            b.HasOne(x => x.ThongBao).WithMany(p => p.DsNhatKyEmail).HasForeignKey(x => x.MaThongBao).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<NhomBenh>(b =>
        {
            b.ToTable("NhomBenh");
            b.HasKey(x => x.MaNhomBenh);
            b.Property(x => x.MaNhomBenh).HasColumnName("maNhomBenh").HasMaxLength(50);
            b.Property(x => x.TenNhomBenh).HasColumnName("tenNhomBenh").HasMaxLength(200);
            b.Property(x => x.MoTa).HasColumnName("moTa").HasColumnType("text");
        });
        mb.Entity<PhacDoTiem>(b =>
        {
            b.ToTable("PhacDoTiem");
            b.HasKey(x => x.MaPhacDo);
            b.Property(x => x.MaPhacDo).HasColumnName("maPhacDo").HasMaxLength(50);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MuiThu).HasColumnName("muiThu");
            b.Property(x => x.KhoangCachNgay).HasColumnName("khoangCachNgay");
            b.Property(x => x.DoTuoiToiThieu).HasColumnName("doTuoiToiThieu");
            b.Property(x => x.GhiChu).HasColumnName("ghiChu").HasColumnType("text");
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsPhacDoTiem).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<PhieuDangKy>(b =>
        {
            b.ToTable("PhieuDangKy");
            b.HasKey(x => x.MaPhieu);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.MaHoSo).HasColumnName("maHoSo").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.MaKhungGio).HasColumnName("maKhungGio").HasMaxLength(50);
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.MaNguoiTiepNhan).HasColumnName("maNguoiTiepNhan").HasMaxLength(50);
            b.Property(x => x.SoDon).HasColumnName("soDon").HasMaxLength(20);
            b.Property(x => x.TongTien).HasColumnName("tongTien").HasPrecision(12, 2);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.Property(x => x.TrangThaiThanhToan).HasColumnName("trangThaiThanhToan").HasMaxLength(30);
            b.Property(x => x.LyDo).HasColumnName("lyDo").HasColumnType("text");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.NgayCapNhat).HasColumnName("ngayCapNhat");
            b.HasOne(x => x.TaiKhoan).WithMany().HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.HoSo).WithMany(p => p.DsPhieuDangKy).HasForeignKey(x => x.MaHoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CoSo).WithMany(p => p.DsPhieuDangKy).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.KhungGio).WithMany(p => p.DsPhieuDangKy).HasForeignKey(x => x.MaKhungGio).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Dot).WithMany(p => p.DsPhieuDangKy).HasForeignKey(x => x.MaDot).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiTiepNhan).WithMany().HasForeignKey(x => x.MaNguoiTiepNhan).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<PhuongXa>(b =>
        {
            b.ToTable("PhuongXa");
            b.HasKey(x => x.MaPhuongXa);
            b.Property(x => x.MaPhuongXa).HasColumnName("maPhuongXa").HasMaxLength(10);
            b.Property(x => x.TenPhuongXa).HasColumnName("tenPhuongXa").HasMaxLength(100);
            b.Property(x => x.Loai).HasColumnName("loai").HasMaxLength(20);
        });
        mb.Entity<RefreshToken>(b =>
        {
            b.ToTable("RefreshToken");
            b.HasKey(x => x.MaRefreshToken);
            b.Property(x => x.MaRefreshToken).HasColumnName("maRefreshToken").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.Token).HasColumnName("token").HasColumnType("text");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.NgayHetHan).HasColumnName("ngayHetHan");
            b.Property(x => x.HetHanKhongHoatDong).HasColumnName("hetHanKhongHoatDong");
            b.HasOne(x => x.TaiKhoan).WithMany(p => p.DsRefreshToken).HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<TaiKhoan>(b =>
        {
            b.ToTable("TaiKhoan");
            b.HasKey(x => x.MaTaiKhoan);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.MaVaiTro).HasColumnName("maVaiTro").HasMaxLength(50);
            b.Property(x => x.MaCoSo).HasColumnName("maCoSo").HasMaxLength(50);
            b.Property(x => x.HoTen).HasColumnName("hoTen").HasMaxLength(100);
            b.Property(x => x.SoDienThoai).HasColumnName("soDienThoai").HasMaxLength(15);
            b.Property(x => x.Email).HasColumnName("email").HasMaxLength(100);
            b.Property(x => x.Cccd).HasColumnName("cccd").HasMaxLength(12);
            b.Property(x => x.MatKhau).HasColumnName("matKhau").HasMaxLength(255);
            b.Property(x => x.AnhDaiDien).HasColumnName("anhDaiDien").HasMaxLength(255);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(20);
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.HasOne(x => x.VaiTro).WithMany(p => p.DsTaiKhoan).HasForeignKey(x => x.MaVaiTro).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CoSo).WithMany(p => p.DsTaiKhoan).HasForeignKey(x => x.MaCoSo).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<TaiLieuAi>(b =>
        {
            b.ToTable("TaiLieuAi");
            b.HasKey(x => x.MaTaiLieu);
            b.Property(x => x.MaTaiLieu).HasColumnName("maTaiLieu").HasMaxLength(50);
            b.Property(x => x.MaNguoiTao).HasColumnName("maNguoiTao").HasMaxLength(50);
            b.Property(x => x.TenTaiLieu).HasColumnName("tenTaiLieu").HasMaxLength(200);
            b.Property(x => x.LoaiTaiLieu).HasColumnName("loaiTaiLieu").HasMaxLength(50);
            b.Property(x => x.DuongDanFile).HasColumnName("duongDanFile").HasMaxLength(255);
            b.Property(x => x.TrangThai).HasColumnName("trangThai");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.HasOne(x => x.NguoiTao).WithMany(p => p.DsTaiLieuAi).HasForeignKey(x => x.MaNguoiTao).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<ThanhToan>(b =>
        {
            b.ToTable("ThanhToan");
            b.HasKey(x => x.MaThanhToan);
            b.Property(x => x.MaThanhToan).HasColumnName("maThanhToan").HasMaxLength(50);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaNguoiThu).HasColumnName("maNguoiThu").HasMaxLength(50);
            b.Property(x => x.PhuongThuc).HasColumnName("phuongThuc").HasMaxLength(30);
            b.Property(x => x.SoTien).HasColumnName("soTien").HasPrecision(12, 2);
            b.Property(x => x.MaGiaoDich).HasColumnName("maGiaoDich").HasMaxLength(100);
            b.Property(x => x.TrangThai).HasColumnName("trangThai").HasMaxLength(30);
            b.Property(x => x.SoTienHoan).HasColumnName("soTienHoan").HasPrecision(12, 2);
            b.Property(x => x.NgayThanhToan).HasColumnName("ngayThanhToan");
            b.HasOne(x => x.Phieu).WithMany(p => p.DsThanhToan).HasForeignKey(x => x.MaPhieu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiThu).WithMany(p => p.DsThanhToan).HasForeignKey(x => x.MaNguoiThu).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<TheoDoiSauTiem>(b =>
        {
            b.ToTable("TheoDoiSauTiem");
            b.HasKey(x => x.MaTheoDoi);
            b.Property(x => x.MaTheoDoi).HasColumnName("maTheoDoi").HasMaxLength(50);
            b.Property(x => x.MaLichSu).HasColumnName("maLichSu").HasMaxLength(50);
            b.Property(x => x.MaNguoiTheoDoi).HasColumnName("maNguoiTheoDoi").HasMaxLength(50);
            b.Property(x => x.ThoiGianBatDau).HasColumnName("thoiGianBatDau");
            b.Property(x => x.ThoiGianKetThuc).HasColumnName("thoiGianKetThuc");
            b.Property(x => x.CoPhanUng).HasColumnName("coPhanUng");
            b.Property(x => x.MucDo).HasColumnName("mucDo").HasMaxLength(20);
            b.Property(x => x.MoTaPhanUng).HasColumnName("moTaPhanUng").HasColumnType("text");
            b.Property(x => x.XuLy).HasColumnName("xuLy").HasColumnType("text");
            b.Property(x => x.KetLuan).HasColumnName("ketLuan").HasMaxLength(50);
            b.HasOne(x => x.LichSu).WithOne().HasForeignKey<TheoDoiSauTiem>(x => x.MaLichSu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiTheoDoi).WithMany(p => p.DsTheoDoiSauTiem).HasForeignKey(x => x.MaNguoiTheoDoi).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<ThongBao>(b =>
        {
            b.ToTable("ThongBao");
            b.HasKey(x => x.MaThongBao);
            b.Property(x => x.MaThongBao).HasColumnName("maThongBao").HasMaxLength(50);
            b.Property(x => x.MaNguoiNhan).HasColumnName("maNguoiNhan").HasMaxLength(50);
            b.Property(x => x.MaPhieu).HasColumnName("maPhieu").HasMaxLength(50);
            b.Property(x => x.MaDot).HasColumnName("maDot").HasMaxLength(50);
            b.Property(x => x.TieuDe).HasColumnName("tieuDe").HasMaxLength(200);
            b.Property(x => x.NoiDung).HasColumnName("noiDung").HasColumnType("text");
            b.Property(x => x.LoaiThongBao).HasColumnName("loaiThongBao").HasMaxLength(50);
            b.Property(x => x.KenhGui).HasColumnName("kenhGui").HasMaxLength(20);
            b.Property(x => x.DaDoc).HasColumnName("daDoc");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.HasOne(x => x.NguoiNhan).WithMany(p => p.DsThongBao).HasForeignKey(x => x.MaNguoiNhan).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Phieu).WithMany(p => p.DsThongBao).HasForeignKey(x => x.MaPhieu).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Dot).WithMany(p => p.DsThongBao).HasForeignKey(x => x.MaDot).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<TinNhan>(b =>
        {
            b.ToTable("TinNhan");
            b.HasKey(x => x.MaTinNhan);
            b.Property(x => x.MaTinNhan).HasColumnName("maTinNhan").HasMaxLength(50);
            b.Property(x => x.MaCuocTroChuyen).HasColumnName("maCuocTroChuyen").HasMaxLength(50);
            b.Property(x => x.MaNguoiGui).HasColumnName("maNguoiGui").HasMaxLength(50);
            b.Property(x => x.LoaiNguoiGui).HasColumnName("loaiNguoiGui").HasMaxLength(20);
            b.Property(x => x.NoiDung).HasColumnName("noiDung").HasColumnType("text");
            b.Property(x => x.DaDoc).HasColumnName("daDoc");
            b.Property(x => x.ThoiGianGui).HasColumnName("thoiGianGui");
            b.HasOne(x => x.CuocTroChuyen).WithMany(p => p.DsTinNhan).HasForeignKey(x => x.MaCuocTroChuyen).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NguoiGui).WithMany(p => p.DsTinNhan).HasForeignKey(x => x.MaNguoiGui).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<Vaccine>(b =>
        {
            b.ToTable("Vaccine");
            b.HasKey(x => x.MaVaccine);
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MaHang).HasColumnName("maHang").HasMaxLength(50);
            b.Property(x => x.MaChuongTrinh).HasColumnName("maChuongTrinh").HasMaxLength(50);
            b.Property(x => x.TenVaccine).HasColumnName("tenVaccine").HasMaxLength(200);
            b.Property(x => x.NguonGoc).HasColumnName("nguonGoc").HasMaxLength(100);
            b.Property(x => x.DoTuoiTu).HasColumnName("doTuoiTu");
            b.Property(x => x.DoTuoiDen).HasColumnName("doTuoiDen");
            b.Property(x => x.SoMui).HasColumnName("soMui");
            b.Property(x => x.DonViTinh).HasColumnName("donViTinh").HasMaxLength(20);
            b.Property(x => x.SoLieuMoiDonVi).HasColumnName("soLieuMoiDonVi");
            b.Property(x => x.LieuLuong).HasColumnName("lieuLuong").HasPrecision(4, 2);
            b.Property(x => x.DuongDung).HasColumnName("duongDung").HasMaxLength(20);
            b.Property(x => x.Gia).HasColumnName("gia").HasPrecision(12, 2);
            b.Property(x => x.ChongChiDinh).HasColumnName("chongChiDinh").HasColumnType("text");
            b.Property(x => x.MoTa).HasColumnName("moTa").HasColumnType("text");
            b.Property(x => x.HinhAnh).HasColumnName("hinhAnh").HasMaxLength(255);
            b.Property(x => x.TrangThai).HasColumnName("trangThai");
            b.HasOne(x => x.Hang).WithMany(p => p.DsVaccine).HasForeignKey(x => x.MaHang).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.ChuongTrinh).WithMany(p => p.DsVaccine).HasForeignKey(x => x.MaChuongTrinh).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<VaccineNhomBenh>(b =>
        {
            b.ToTable("VaccineNhomBenh");
            b.HasKey(x => new { x.MaVaccine, x.MaNhomBenh });
            b.Property(x => x.MaVaccine).HasColumnName("maVaccine").HasMaxLength(50);
            b.Property(x => x.MaNhomBenh).HasColumnName("maNhomBenh").HasMaxLength(50);
            b.HasOne(x => x.Vaccine).WithMany(p => p.DsVaccineNhomBenh).HasForeignKey(x => x.MaVaccine).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.NhomBenh).WithMany(p => p.DsVaccineNhomBenh).HasForeignKey(x => x.MaNhomBenh).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<VaiTro>(b =>
        {
            b.ToTable("VaiTro");
            b.HasKey(x => x.MaVaiTro);
            b.Property(x => x.MaVaiTro).HasColumnName("maVaiTro").HasMaxLength(50);
            b.Property(x => x.TenVaiTro).HasColumnName("tenVaiTro").HasMaxLength(50);
            b.Property(x => x.MoTa).HasColumnName("moTa").HasMaxLength(255);
        });
        mb.Entity<XacThucOtp>(b =>
        {
            b.ToTable("XacThucOtp");
            b.HasKey(x => x.MaOtp);
            b.Property(x => x.MaOtp).HasColumnName("maOtp").HasMaxLength(50);
            b.Property(x => x.MaTaiKhoan).HasColumnName("maTaiKhoan").HasMaxLength(50);
            b.Property(x => x.MaCode).HasColumnName("maCode").HasMaxLength(10);
            b.Property(x => x.LoaiOtp).HasColumnName("loaiOtp");
            b.Property(x => x.DaSuDung).HasColumnName("daSuDung");
            b.Property(x => x.NgayTao).HasColumnName("ngayTao");
            b.Property(x => x.NgayHetHan).HasColumnName("ngayHetHan");
            b.HasOne(x => x.TaiKhoan).WithMany(p => p.DsXacThucOtp).HasForeignKey(x => x.MaTaiKhoan).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
