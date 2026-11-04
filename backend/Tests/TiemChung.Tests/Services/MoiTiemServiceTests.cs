using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Services;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class MoiTiemServiceTests : TcmrTestBase
{
    private readonly MoiTiemService _service;

    public MoiTiemServiceTests(TestDatabase database) : base(database)
    {
        _service = new MoiTiemService(Db, TaoDieuKienService(), TaoThongBaoService());
    }

    [Fact]
    public async Task XemTruoc_TreDenHanTrongDoTuoi_CoTrongDanhSachKemMuiCanTiem()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync();

        var kq = await _service.XemTruocAsync(dot.MaDot);

        var ungVien = Assert.Single(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
        Assert.True(ungVien.SeMoi);
        Assert.Contains(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1);
        Assert.Contains(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin bại liệt uống") && m.MuiThu == 1);
        Assert.DoesNotContain(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin Sởi"));
    }

    [Fact]
    public async Task XemTruoc_NguoiLonNgoaiDoTuoi_KhongCoTrongDanhSach()
    {
        var dot = await TaoDotAsync();
        var (_, nguoiLon) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == nguoiLon.MaHoSo);
    }

    [Fact]
    public async Task XemTruoc_DaTiemCacMuiDenHan_KhongCoTrongDanhSach()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync();
        await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin 5 trong 1"), GioVietNam.Today.AddDays(-1));
        await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin bại liệt uống"), GioVietNam.Today.AddDays(-1));

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
    }

    [Fact]
    public async Task Gui_MotThongBaoChoMoiTaiKhoan_KhongMoiLaiLanSau()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        Db.HoSoBenhNhan.Add(new HoSoBenhNhan
        {
            MaTaiKhoan = tk.MaTaiKhoan, HoTen = "Bé Hai", NgaySinh = tre.NgaySinh, GioiTinh = GioiTinh.Nam, QuanHe = QuanHe.Con,
            NgayTao = DateTime.UtcNow,
        });
        await Db.SaveChangesAsync();

        var lan1 = await _service.GuiAsync(dot.MaDot);
        var lan2 = await _service.GuiAsync(dot.MaDot);

        Assert.True(lan1 > 0);
        Assert.Equal(0, lan2);
        var thongBao = await Db.ThongBao.AsNoTracking()
            .SingleAsync(t => t.MaNguoiNhan == tk.MaTaiKhoan && t.LoaiThongBao == LoaiThongBao.MoiTiemTcmr && t.MaDot == dot.MaDot);
        Assert.Contains("Bé Hai", thongBao.NoiDung);
        Assert.Contains(tre.HoTen, thongBao.NoiDung);
        Assert.True((await _service.XemTruocAsync(dot.MaDot)).DanhSach.Where(u => u.MaTaiKhoan == tk.MaTaiKhoan).All(u => u.DaMoi));
    }

    [Fact]
    public async Task Gui_HoSoDaDangKy_KhongMoi()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(dot, tk, tre);

        await _service.GuiAsync(dot.MaDot);

        Assert.Equal(0, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.MoiTiemTcmr, dot.MaDot));
        Assert.True((await _service.XemTruocAsync(dot.MaDot)).DanhSach.Single(u => u.MaHoSo == tre.MaHoSo).DaDangKy);
    }

    [Fact]
    public async Task XemTruoc_DotDaHuy_BaoXungDot()
    {
        var dot = await TaoDotAsync(trangThai: TrangThaiDot.DaHuy);

        await Assert.ThrowsAsync<ConflictException>(() => _service.XemTruocAsync(dot.MaDot));
    }
}
