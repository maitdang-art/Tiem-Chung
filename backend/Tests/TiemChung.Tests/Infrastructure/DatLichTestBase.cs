using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Tests.Infrastructure;

/// <summary>Dữ liệu dựng sẵn cho test module Đặt lịch & thanh toán: khung giờ riêng, phiếu dịch vụ/TCMR, giỏ.</summary>
public abstract class DatLichTestBase(TestDatabase database) : ServiceTestBase(database)
{
    protected readonly TestDatabase Database = database;

    protected LichTiemRuleEngine RuleEngine => new(Db);
    protected HoSoService HoSoService => new(Db, CurrentUser, RuleEngine);

    protected Vaccine Vaxigrip => TimVaccine("Vaxigrip");
    protected Vaccine TyphimVi => TimVaccine("Typhim");
    protected Vaccine Hexaxim => TimVaccine("Hexaxim");

    /// <summary>Khung giờ riêng của test tại trung tâm dịch vụ mẫu (không đụng khung giờ seed).</summary>
    protected async Task<KhungGio> TaoKhungGioAsync(
        int soNgayToi = 3, int toiDa = 10, int daDat = 0, TimeOnly? gioBatDau = null, TimeOnly? gioKetThuc = null)
    {
        var coSo = await Db.CoSoYTe.FirstAsync(c => c.TenCoSo.StartsWith("Trung tâm Tiêm chủng Hải Châu"));
        var khungGio = new KhungGio
        {
            MaCoSo = coSo.MaCoSo, Ngay = GioVietNam.Today.AddDays(soNgayToi), GioBatDau = gioBatDau ?? new TimeOnly(18, 0),
            GioKetThuc = gioKetThuc ?? new TimeOnly(19, 0), SoLuongToiDa = toiDa, SoLuongDaDat = daDat,
        };
        Db.KhungGio.Add(khungGio);
        await Db.SaveChangesAsync();
        return khungGio;
    }

    protected async Task ThemVaoGioAsync(HoSoBenhNhan hoSo, params Vaccine[] dsVaccine)
    {
        Db.DanhSachDangKy.AddRange(dsVaccine.Select(v => new DanhSachDangKy
        {
            MaHoSo = hoSo.MaHoSo, MaVaccine = v.MaVaccine, MaTaiKhoan = hoSo.MaTaiKhoan ?? throw new InvalidOperationException("Hồ sơ test phải gắn tài khoản."), NgayThem = DateTime.UtcNow,
        }));
        await Db.SaveChangesAsync();
    }

    /// <summary>Phiếu dịch vụ 1 vaccine, giữ 1 chỗ của khung giờ.</summary>
    protected async Task<PhieuDangKy> TaoPhieuDichVuAsync(
        HoSoBenhNhan hoSo, KhungGio khungGio, Vaccine vaccine, string trangThai = TrangThaiPhieu.DaDatLich,
        string trangThaiThanhToan = TrangThaiThanhToanPhieu.ChuaThanhToan)
    {
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = hoSo.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = khungGio.MaCoSo, MaKhungGio = khungGio.MaKhungGio,
            TongTien = vaccine.Gia, TrangThai = trangThai,
            TrangThaiThanhToan = trangThaiThanhToan, NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
            DsChiTietPhieuDangKy =
            [
                new ChiTietPhieuDangKy { MaVaccine = vaccine.MaVaccine, MuiThu = 1, DonGia = vaccine.Gia, TrangThai = TrangThaiChiTiet.ChoTiem },
            ],
        };
        Db.PhieuDangKy.Add(phieu);
        await Db.KhungGio.Where(k => k.MaKhungGio == khungGio.MaKhungGio)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat + 1));
        await Db.SaveChangesAsync();
        return phieu;
    }

    /// <summary>Phiếu TCMR theo đợt tiêm mẫu (do module TCMR tạo): miễn phí, không có khung giờ.</summary>
    protected async Task<PhieuDangKy> TaoPhieuTcmrAsync(HoSoBenhNhan hoSo)
    {
        var dot = await Db.DotTiemChung.AsNoTracking().FirstAsync();
        var vaccine = TimVaccine("Vắc xin 5 trong 1");
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = hoSo.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = dot.MaCoSo, MaDot = dot.MaDot,
            TongTien = 0, TrangThai = TrangThaiPhieu.DaDatLich,
            TrangThaiThanhToan = TrangThaiThanhToanPhieu.MienPhi, NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
            DsChiTietPhieuDangKy =
            [
                new ChiTietPhieuDangKy { MaVaccine = vaccine.MaVaccine, MuiThu = 1, DonGia = 0, TrangThai = TrangThaiChiTiet.ChoTiem },
            ],
        };
        Db.PhieuDangKy.Add(phieu);
        await Db.SaveChangesAsync();
        return phieu;
    }

    protected Task<KhungGio> DocKhungGioAsync(string maKhungGio) =>
        Db.KhungGio.AsNoTracking().FirstAsync(k => k.MaKhungGio == maKhungGio);

    protected Task<PhieuDangKy> DocPhieuAsync(string maPhieu) =>
        Db.PhieuDangKy.AsNoTracking().Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan)
            .FirstAsync(p => p.MaPhieu == maPhieu);
}
