using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Services.DanhMuc;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DanhMuc;

public class CoSoServiceTests : ServiceTestBase
{
    private readonly CoSoService _service;

    public CoSoServiceTests(TestDatabase database) : base(database)
    {
        _service = new CoSoService(Db);
    }

    private static LuuCoSoRequest Request(string ten) =>
        new(ten, "1 Bạch Đằng, Đà Nẵng", PhuongHaiChau, "02363999999", "7h–17h");

    [Fact]
    public async Task NgungHoatDong_KhongHienThiCongKhai_VanCoTrongDanhSachQuanTri()
    {
        var ma = await _service.TaoAsync(Request("Cơ sở ngừng test"));

        await _service.DoiTrangThaiAsync(ma, false);

        Assert.DoesNotContain(await _service.LayDangHoatDongAsync(), c => c.MaCoSo == ma);
        Assert.Contains(await _service.LayTatCaAsync(), c => c.MaCoSo == ma && !c.TrangThai);
    }

    [Fact]
    public async Task CapNhat_LuuThongTinMoi()
    {
        var ma = await _service.TaoAsync(Request("Cơ sở cập nhật test"));

        await _service.CapNhatAsync(ma, Request("Cơ sở cập nhật test 2") with { SoDienThoai = "" });

        var coSo = (await _service.LayTatCaAsync()).Single(c => c.MaCoSo == ma);
        Assert.Equal("Cơ sở cập nhật test 2", coSo.TenCoSo);
        Assert.Null(coSo.SoDienThoai);
    }

    [Fact]
    public async Task Tao_TrungTen_BaoXungDot()
    {
        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(Request("Trung tâm Tiêm chủng Hải Châu (mẫu)")));
    }

    [Fact]
    public async Task Xoa_CoSoChuaCoDuLieu_ThanhCong()
    {
        var ma = await _service.TaoAsync(Request("Cơ sở xóa test"));

        await _service.XoaAsync(ma);

        Assert.False(await Db.CoSoYTe.AnyAsync(c => c.MaCoSo == ma));
    }

    [Fact]
    public async Task Xoa_CoSoDaCoNhanVien_BaoXungDot()
    {
        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(LeTanMau.MaCoSo!));
    }

    [Fact]
    public async Task Tao_PhuongXaKhongHopLe_BaoLoiTheoTruong()
    {
        var loi = await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(Request("Cơ sở sai phường") with { MaPhuongXa = "99999" }));
        Assert.Contains("maPhuongXa", loi.Errors!.Keys);
    }
}
