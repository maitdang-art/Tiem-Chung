using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class ThongBaoServiceTests : ServiceTestBase
{
    private readonly ThongBaoService _service;

    public ThongBaoServiceTests(TestDatabase database) : base(database)
    {
        _service = new ThongBaoService(Db, CurrentUser, Realtime);
    }

    [Fact]
    public async Task Tao_LuuVaDayRealtimeChoNguoiNhan()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();

        await _service.TaoAsync(new TaoThongBaoRequest(tk.MaTaiKhoan, "Tiêu đề", "Nội dung", LoaiThongBao.HeThong));

        var gui = Assert.Single(Realtime.DaGui);
        Assert.Equal(NhomRealtime.TaiKhoan(tk.MaTaiKhoan), gui.Nhom);
        DangNhap(tk);
        Assert.Equal(1, await _service.DemChuaDocAsync());
    }

    [Fact]
    public async Task DanhDauDaDoc_GiamSoChuaDoc()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        await _service.TaoNhieuAsync([
            new(tk.MaTaiKhoan, "A", "a", LoaiThongBao.HeThong),
            new(tk.MaTaiKhoan, "B", "b", LoaiThongBao.HeThong),
        ]);
        DangNhap(tk);

        var ds = await _service.LayCuaToiAsync(new ThongBaoQuery());
        await _service.DanhDauDaDocAsync(ds.Data[0].MaThongBao);
        Assert.Equal(1, await _service.DemChuaDocAsync());

        await _service.DanhDauTatCaDaDocAsync();
        Assert.Equal(0, await _service.DemChuaDocAsync());
    }

    [Fact]
    public async Task DanhDauDaDoc_ThongBaoCuaNguoiKhac_Bao404()
    {
        var (a, _) = await TaoNguoiDanMoiAsync();
        var (b, _) = await TaoNguoiDanMoiAsync();
        var ma = await _service.TaoAsync(new TaoThongBaoRequest(a.MaTaiKhoan, "A", "a", LoaiThongBao.HeThong));
        DangNhap(b);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DanhDauDaDocAsync(ma));
    }
}
