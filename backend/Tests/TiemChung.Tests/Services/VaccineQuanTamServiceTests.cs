using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Services;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class VaccineQuanTamServiceTests(TestDatabase database) : ServiceTestBase(database)
{
    private VaccineQuanTamService Service => new(Db, CurrentUser);

    [Fact]
    public async Task DoiTrangThai_BatRoiTat_DanhSachCapNhatTheo()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        var vaccine = TimVaccine("Gardasil");

        Assert.True(await Service.DoiTrangThaiAsync(vaccine.MaVaccine));
        Assert.Equal(vaccine.TenVaccine, Assert.Single(await Service.LayCuaToiAsync()).TenVaccine);

        Assert.False(await Service.DoiTrangThaiAsync(vaccine.MaVaccine));
        Assert.Empty(await Service.LayCuaToiAsync());
    }

    [Fact]
    public async Task LayCuaToi_KhongThayVaccineQuanTamCuaNguoiKhac()
    {
        var (khac, _) = await TaoNguoiDanMoiAsync();
        DangNhap(khac);
        await Service.DoiTrangThaiAsync(TimVaccine("Qdenga").MaVaccine);

        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        Assert.Empty(await Service.LayCuaToiAsync());
    }

    [Fact]
    public async Task DoiTrangThai_VaccineKhongTonTai_Bao404()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() => Service.DoiTrangThaiAsync("KHONG-TON-TAI"));
    }
}
