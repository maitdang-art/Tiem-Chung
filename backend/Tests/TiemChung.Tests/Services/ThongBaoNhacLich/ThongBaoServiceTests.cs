using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.ThongBaoNhacLich;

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
        Assert.NotNull(ma);
        DangNhap(b);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DanhDauDaDocAsync(ma));
    }

    [Fact]
    public async Task Tao_LoaiNhacLich_GuiThemEmail_LoaiHeThongThiKhong()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        var hangDoi = TaoHangDoiEmail();
        var service = new ThongBaoService(Db, CurrentUser, Realtime, hangDoi);

        var ma = await service.TaoAsync(new TaoThongBaoRequest(tk.MaTaiKhoan, "Nhắc lịch", "Mai tiêm", LoaiThongBao.NhacLichTiem));
        await service.TaoAsync(new TaoThongBaoRequest(tk.MaTaiKhoan, "Hệ thống", "Bảo trì", LoaiThongBao.HeThong));

        // Email được xếp hàng cùng lần lưu thông báo, chỉ cho loại quan trọng
        var xepHang = Assert.Single(await Db.NhatKyEmail.AsNoTracking().Where(e => e.NguoiNhan == tk.Email).ToListAsync());
        Assert.Equal(ma, xepHang.MaThongBao);
        Assert.Equal(TrangThaiEmail.ChoGui, xepHang.TrangThai);
        Assert.True(TinHieuEmail.SoLanBao >= 1);

        await hangDoi.GuiLoAsync();
        var thu = Assert.Single(Email.DaGui, x => x.Den == tk.Email);
        Assert.Equal("Nhắc lịch", thu.TieuDe);
    }
}
