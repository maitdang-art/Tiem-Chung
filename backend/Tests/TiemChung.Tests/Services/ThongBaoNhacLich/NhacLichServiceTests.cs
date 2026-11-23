using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.ThongBaoNhacLich;

public class NhacLichServiceTests : TcmrTestBase
{
    private readonly NhacLichService _service;

    public NhacLichServiceTests(TestDatabase database) : base(database)
    {
        _service = new NhacLichService(Db, TaoThongBaoService());
    }

    private Task<int> DemNhacTheoPhieuAsync(string maPhieu) =>
        Db.ThongBao.CountAsync(t => t.MaPhieu == maPhieu && t.LoaiThongBao == LoaiThongBao.NhacLichTiem);

    [Fact]
    public async Task Chay_PhieuTcmrDotNgayMai_NhacDungMotLan()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today.AddDays(1));
        var (tk, tre) = await TaoTreAsync();
        var maPhieu = await DangKyAsync(dot, tk, tre);

        await _service.ChayAsync();
        await _service.ChayAsync();

        Assert.Equal(1, await DemNhacTheoPhieuAsync(maPhieu));
        var tb = await Db.ThongBao.AsNoTracking().FirstAsync(t => t.MaPhieu == maPhieu);
        Assert.Equal(dot.MaDot, tb.MaDot);
        Assert.Equal(tk.MaTaiKhoan, tb.MaNguoiNhan);
    }

    [Fact]
    public async Task Chay_PhieuDichVuKhungGioNgayMai_Nhac()
    {
        var (tk, hoSo) = await TaoTreAsync();
        var khungGio = await Db.KhungGio.FirstAsync(k => k.Ngay == GioVietNam.Today.AddDays(1));
        var hexaxim = TimVaccine("Hexaxim");
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = tk.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = khungGio.MaCoSo, MaKhungGio = khungGio.MaKhungGio,
            TongTien = hexaxim.Gia, TrangThai = TrangThaiPhieu.DaDatLich,
            TrangThaiThanhToan = TrangThaiThanhToanPhieu.DaThanhToan, NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
            DsChiTietPhieuDangKy =
            [
                new ChiTietPhieuDangKy { MaVaccine = hexaxim.MaVaccine, MuiThu = 1, DonGia = hexaxim.Gia, TrangThai = TrangThaiChiTiet.ChoTiem },
            ],
        };
        Db.PhieuDangKy.Add(phieu);
        await Db.SaveChangesAsync();

        await _service.ChayAsync();

        Assert.Equal(1, await DemNhacTheoPhieuAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task Chay_DotTamDung_KhongNhac()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today.AddDays(1));
        var (tk, tre) = await TaoTreAsync();
        var maPhieu = await DangKyAsync(dot, tk, tre);
        dot.TrangThai = TrangThaiDot.TamDung;
        await Db.SaveChangesAsync();

        await _service.ChayAsync();

        Assert.Equal(0, await DemNhacTheoPhieuAsync(maPhieu));
    }

    [Fact]
    public async Task Chay_MuiTiepDenHanTrong3Ngay_NhacDungMotLan()
    {
        var (tk, tre) = await TaoTreAsync(3);
        var lichSu = await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin 5 trong 1"), GioVietNam.Today.AddDays(-28));
        lichSu.NgayHenMuiTiep = GioVietNam.Today.AddDays(2);
        await Db.SaveChangesAsync();

        var lan1 = await _service.ChayAsync();
        await _service.ChayAsync();

        Assert.True(lan1.NhacMuiTiep >= 1);
        var tb = await Db.ThongBao.AsNoTracking()
            .SingleAsync(t => t.MaNguoiNhan == tk.MaTaiKhoan && t.LoaiThongBao == LoaiThongBao.NhacLichTiem);
        Assert.Contains("mũi 2", tb.TieuDe);
    }

    [Fact]
    public async Task Chay_DaTiemMuiSau_KhongNhacMuiTiep()
    {
        var (tk, tre) = await TaoTreAsync(3);
        var vaccine = TimVaccine("Vắc xin bại liệt uống");
        var mui1 = await GhiMuiDaTiemAsync(tre, vaccine, GioVietNam.Today.AddDays(-28));
        mui1.NgayHenMuiTiep = GioVietNam.Today.AddDays(1);
        await GhiMuiDaTiemAsync(tre, vaccine, GioVietNam.Today.AddDays(-1), muiThu: 2);
        await Db.SaveChangesAsync();

        await _service.ChayAsync();

        Assert.Equal(0, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.NhacLichTiem));
    }

    [Fact]
    public async Task Chay_HenMuiTiepConXa_KhongNhac()
    {
        var (tk, tre) = await TaoTreAsync(3);
        var lichSu = await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin 5 trong 1"), GioVietNam.Today.AddDays(-10));
        lichSu.NgayHenMuiTiep = GioVietNam.Today.AddDays(TcmrConstants.SoNgayNhacTruocMuiTiep + 1);
        await Db.SaveChangesAsync();

        await _service.ChayAsync();

        Assert.Equal(0, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.NhacLichTiem));
    }
}
