using Microsoft.EntityFrameworkCore;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Common.Interfaces;

// Sinh tự động từ ERD – không sửa tay.
public partial interface IAppDbContext
{
    DbSet<CauHinhAi> CauHinhAi { get; }
    DbSet<ChiTietPhieuDangKy> ChiTietPhieuDangKy { get; }
    DbSet<ChuongTrinhTiemChung> ChuongTrinhTiemChung { get; }
    DbSet<CoSoYTe> CoSoYTe { get; }
    DbSet<CuocTroChuyen> CuocTroChuyen { get; }
    DbSet<DanhSachDangKy> DanhSachDangKy { get; }
    DbSet<DotTiemChung> DotTiemChung { get; }
    DbSet<DotTiemPhuongXa> DotTiemPhuongXa { get; }
    DbSet<DotTiemVaccine> DotTiemVaccine { get; }
    DbSet<HangSanXuat> HangSanXuat { get; }
    DbSet<HoSoBenhNhan> HoSoBenhNhan { get; }
    DbSet<HoaDon> HoaDon { get; }
    DbSet<KetQuaGoiYLich> KetQuaGoiYLich { get; }
    DbSet<KhamSangLoc> KhamSangLoc { get; }
    DbSet<KhungGio> KhungGio { get; }
    DbSet<LichSuTiem> LichSuTiem { get; }
    DbSet<LichTiemChuongTrinh> LichTiemChuongTrinh { get; }
    DbSet<LoVaccine> LoVaccine { get; }
    DbSet<MoiTiem> MoiTiem { get; }
    DbSet<NhatKyEmail> NhatKyEmail { get; }
    DbSet<NhomBenh> NhomBenh { get; }
    DbSet<PhacDoTiem> PhacDoTiem { get; }
    DbSet<PhieuDangKy> PhieuDangKy { get; }
    DbSet<PhuongXa> PhuongXa { get; }
    DbSet<RefreshToken> RefreshToken { get; }
    DbSet<TaiKhoan> TaiKhoan { get; }
    DbSet<TaiLieuAi> TaiLieuAi { get; }
    DbSet<ThanhToan> ThanhToan { get; }
    DbSet<TheoDoiSauTiem> TheoDoiSauTiem { get; }
    DbSet<ThongBao> ThongBao { get; }
    DbSet<TinNhan> TinNhan { get; }
    DbSet<Vaccine> Vaccine { get; }
    DbSet<VaccineNhomBenh> VaccineNhomBenh { get; }
    DbSet<VaiTro> VaiTro { get; }
    DbSet<XacThucOtp> XacThucOtp { get; }
}
