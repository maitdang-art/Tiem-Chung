using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Tests.Infrastructure;

/// <summary>
/// Dữ liệu cho test quy trình tại cơ sở. Mỗi test tự tạo vaccine, lô, phiếu riêng (phiếu do module đặt lịch/TCMR tạo
/// nên ở đây ghi thẳng vào CSDL) để không phụ thuộc thứ tự chạy.
/// </summary>
public abstract class TaiCoSoTestBase(TestDatabase database) : ServiceTestBase(database)
{
    protected TaiKhoan LeTanThanhKhe => TimTaiKhoan("0900000012");
    protected TaiKhoan DieuDuongThanhKhe => TimTaiKhoan("0900000014");

    /// <summary>Trung tâm Tiêm chủng Hải Châu – nơi làm việc của LeTanMau/BacSiMau/DieuDuongMau.</summary>
    protected string CoSoHaiChau => LeTanMau.MaCoSo!;

    protected ThongBaoService TaoThongBaoService() => new(Db, CurrentUser, Realtime);

    /// <summary>Vaccine riêng của test, phác đồ 2 mũi cách nhau 30 ngày, không giới hạn tuổi (trừ khi truyền).</summary>
    protected async Task<Vaccine> TaoVaccineAsync(
        bool tcmr = false, decimal gia = 500_000, int? doTuoiTu = null, string duongDung = DuongDung.TiemBap)
    {
        var loai = tcmr ? LoaiChuongTrinh.Tcmr : LoaiChuongTrinh.DichVu;
        var mau = await Db.Vaccine.AsNoTracking().FirstAsync(v => v.ChuongTrinh.LoaiChuongTrinh == loai);
        var vaccine = new Vaccine
        {
            MaHang = mau.MaHang, MaChuongTrinh = mau.MaChuongTrinh, TenVaccine = $"Vaccine test {Guid.NewGuid():N}",
            SoMui = 2, Gia = tcmr ? 0 : gia, DoTuoiTu = doTuoiTu, TrangThai = true,
            DonViTinh = DonViTinh.BomTiem, SoLieuMoiDonVi = 1, LieuLuong = 0.5m, DuongDung = duongDung,
        };
        Db.Vaccine.Add(vaccine);
        Db.PhacDoTiem.AddRange(
            new PhacDoTiem { Vaccine = vaccine, MuiThu = 1, KhoangCachNgay = 0 },
            new PhacDoTiem { Vaccine = vaccine, MuiThu = 2, KhoangCachNgay = 30 });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return vaccine;
    }

    protected async Task<LoVaccine> TaoLoAsync(
        Vaccine vaccine, DateOnly hanSuDung, int soLuongTon = 10, string nguonCap = NguonCap.Mua, string? maCoSo = null)
    {
        var lo = new LoVaccine
        {
            MaVaccine = vaccine.MaVaccine, MaCoSo = maCoSo ?? CoSoHaiChau, SoLo = $"LO{Random.Shared.Next(100_000, 999_999)}",
            HanSuDung = hanSuDung, NgayNhap = GioVietNam.Today.AddDays(-5), NguonCap = nguonCap, SoLuongNhap = 50,
            SoLuongTon = soLuongTon, DonViTinh = DonViTinh.BomTiem, SoLieuMoiDonVi = 1, SoLieuHuy = 0,
        };
        Db.LoVaccine.Add(lo);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return lo;
    }

    /// <summary>Phiếu dịch vụ của một người dân mới, gắn khung giờ riêng (đã đặt 1 chỗ) tại cơ sở.</summary>
    protected async Task<PhieuDangKy> TaoPhieuDichVuAsync(
        Vaccine[] vaccine, string trangThai = TrangThaiPhieu.DaDatLich, string trangThaiChiTiet = TrangThaiChiTiet.ChoTiem,
        bool daThanhToan = false, DateOnly? ngay = null, string? maCoSo = null)
    {
        var coSo = maCoSo ?? CoSoHaiChau;
        var khungGio = new KhungGio
        {
            MaCoSo = coSo, Ngay = ngay ?? GioVietNam.Today, GioBatDau = new TimeOnly(8, 0), GioKetThuc = new TimeOnly(9, 0),
            SoLuongToiDa = 10, SoLuongDaDat = 1,
        };
        Db.KhungGio.Add(khungGio);
        var phieu = await TaoPhieuAsync(vaccine, coSo, trangThai, trangThaiChiTiet,
            daThanhToan ? TrangThaiThanhToanPhieu.DaThanhToan : TrangThaiThanhToanPhieu.ChuaThanhToan,
            p => p.KhungGio = khungGio);
        return phieu;
    }

    /// <summary>Phiếu TCMR (miễn phí, đã đặt lịch) gắn một đợt tiêm đang diễn ra hôm nay tại cơ sở.</summary>
    protected async Task<PhieuDangKy> TaoPhieuTcmrAsync(
        Vaccine[] vaccine, string trangThai = TrangThaiPhieu.DaDatLich, string trangThaiChiTiet = TrangThaiChiTiet.ChoTiem,
        string? maCoSo = null)
    {
        var coSo = maCoSo ?? CoSoHaiChau;
        var tcmr = await Db.ChuongTrinhTiemChung.FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr);
        var dot = new DotTiemChung
        {
            MaChuongTrinh = tcmr.MaChuongTrinh, MaCoSo = coSo, MaNguoiTao = QuanTriMau.MaTaiKhoan, TenDot = "Đợt TCMR test",
            NgayBatDau = GioVietNam.Today, NgayKetThuc = GioVietNam.Today, GioBatDau = new TimeOnly(7, 30), GioKetThuc = new TimeOnly(11, 0),
            SoLuongToiDa = 50, TrangThai = TrangThaiDot.DangDienRa,
        };
        Db.DotTiemChung.Add(dot);
        return await TaoPhieuAsync(vaccine, coSo, trangThai, trangThaiChiTiet, TrangThaiThanhToanPhieu.MienPhi, p => p.Dot = dot);
    }

    /// <summary>Đặt lại thời điểm bắt đầu theo dõi về quá khứ để giả lập đã theo dõi đủ lâu.</summary>
    protected async Task LuiGioTheoDoiAsync(string maTheoDoi, int soPhut)
    {
        await Db.TheoDoiSauTiem.Where(t => t.MaTheoDoi == maTheoDoi)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.ThoiGianBatDau, DateTime.UtcNow.AddMinutes(-soPhut)));
        Db.ChangeTracker.Clear();
    }

    protected Task<PhieuDangKy> DocPhieuAsync(string maPhieu) =>
        Db.PhieuDangKy.AsNoTracking()
            .Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan).Include(p => p.KhungGio)
            .FirstAsync(p => p.MaPhieu == maPhieu);

    private async Task<PhieuDangKy> TaoPhieuAsync(
        Vaccine[] vaccine, string coSo, string trangThai, string trangThaiChiTiet, string trangThaiThanhToan, Action<PhieuDangKy> ganLich)
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var tongTien = vaccine.Sum(v => v.Gia);
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = tk.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = coSo, TongTien = tongTien,
            TrangThai = trangThai, TrangThaiThanhToan = trangThaiThanhToan, NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
        };
        ganLich(phieu);
        foreach (var v in vaccine)
            phieu.DsChiTietPhieuDangKy.Add(new ChiTietPhieuDangKy
            {
                MaVaccine = v.MaVaccine, MuiThu = 1, DonGia = v.Gia, TrangThai = trangThaiChiTiet,
            });
        if (trangThaiThanhToan == TrangThaiThanhToanPhieu.DaThanhToan)
            phieu.DsThanhToan.Add(new ThanhToan
            {
                PhuongThuc = PhuongThucThanhToan.VnPay, SoTien = tongTien, MaGiaoDich = "VNP-TEST",
                TrangThai = TrangThaiThanhToan.ThanhCong, NgayThanhToan = DateTime.UtcNow,
            });
        Db.PhieuDangKy.Add(phieu);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return phieu;
    }
}
