using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Services;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class HoSoServiceTests : ServiceTestBase
{
    private readonly HoSoService _service;

    public HoSoServiceTests(TestDatabase database) : base(database)
    {
        _service = new HoSoService(Db, CurrentUser, new LichTiemRuleEngine(Db));
    }

    private static LuuHoSoRequest Request(string ten = "Bé Na", string quanHe = QuanHe.Con) =>
        new(ten, GioVietNam.Today.AddMonths(-5), GioiTinh.Nu, quanHe, null, "Đà Nẵng", null, null);

    [Fact]
    public async Task LayCuaToi_ChiTraHoSoCuaTaiKhoanDangNhap_BanThanDauTien()
    {
        DangNhapNguoiDan();

        var ds = await _service.LayCuaToiAsync();

        Assert.Equal(3, ds.Count);
        Assert.Equal(QuanHe.BanThan, ds[0].QuanHe);
    }

    [Fact]
    public async Task Tao_CapNhat_Xoa_HoSo()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        var ma = await _service.TaoAsync(Request());
        await _service.CapNhatAsync(ma, Request("Bé Na Na"));
        Assert.Equal("Bé Na Na", (await _service.LayAsync(ma)).HoTen);

        await _service.XoaAsync(ma);
        Assert.False(await Db.HoSoBenhNhan.AnyAsync(h => h.MaHoSo == ma));
    }

    [Fact]
    public async Task Tao_HaiHoSoBanThan_BaoXungDot()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync(); // đã có hồ sơ bản thân
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(Request("Tôi", QuanHe.BanThan)));
    }

    [Fact]
    public async Task Tao_NgaySinhTuongLai_BaoLoi()
    {
        DangNhapNguoiDan();
        var req = Request() with { NgaySinh = GioVietNam.Today.AddDays(1) };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task NguoiDanKhac_KhongXemDuocHoSo()
    {
        var an = TimHoSo("Trần Gia An");
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayAsync(an.MaHoSo));
    }

    [Fact]
    public async Task NhanVien_XemDuocHoSoNguoiDan()
    {
        DangNhap(BacSiMau);

        var hoSo = await _service.LayAsync(TimHoSo("Trần Gia An").MaHoSo);

        Assert.Equal("Trần Gia An", hoSo.HoTen);
    }

    [Fact]
    public async Task LichDeXuat_TreHaiThang_CoMuiDenHan()
    {
        DangNhapNguoiDan();

        var lich = await _service.LichDeXuatAsync(TimHoSo("Trần Gia An").MaHoSo);

        Assert.Contains(lich, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1 && m.TrangThai == "DEN_HAN");
    }
}
