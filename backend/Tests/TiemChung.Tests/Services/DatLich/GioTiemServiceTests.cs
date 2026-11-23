using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.HoSo;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class GioTiemServiceTests(TestDatabase database) : DatLichTestBase(database)
{
    private GioTiemService Service => new(Db, CurrentUser, HoSoService, RuleEngine);

    [Fact]
    public async Task Them_VaccineDichVuHopLe_CoTrongGioNhomTheoHoSo()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Vaxigrip.MaVaccine));
        await Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, TyphimVi.MaVaccine));

        var gio = Assert.Single(await Service.LayCuaToiAsync());
        Assert.Equal(hoSo.MaHoSo, gio.MaHoSo);
        Assert.Equal(2, gio.DsVaccine.Count);
        Assert.Equal(Vaxigrip.Gia + TyphimVi.Gia, gio.TongTien);
        Assert.All(gio.DsVaccine, v => Assert.True(v.DieuKien.DuocTiem));
        Assert.Equal(2, await Service.DemAsync());
    }

    [Fact]
    public async Task Them_VaccineTcmr_BaoLoi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-3));
        DangNhap(tk);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, TimVaccine("Vắc xin 5 trong 1").MaVaccine)));
        Assert.Contains("tiêm chủng mở rộng", ex.Message);
    }

    [Fact]
    public async Task Them_QuaDoTuoi_BaoLyDoCuaRuleEngine()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(); // người lớn, Hexaxim chỉ tiêm đến 24 tháng
        DangNhap(tk);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() => Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Hexaxim.MaVaccine)));
        Assert.Contains("quá độ tuổi", ex.Message);
    }

    [Fact]
    public async Task Them_ChuaDuTuoiQuaXa_BaoLoi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-3)); // Varivax từ 12 tháng
        DangNhap(tk);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, TimVaccine("Varivax").MaVaccine)));
        Assert.Contains("Chưa đủ tuổi", ex.Message);
    }

    [Fact]
    public async Task Them_SapDuTuoi_VanChoThem_KemNgaySomNhat()
    {
        var duTuoi = GioVietNam.Today.AddDays(10);
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(duTuoi.AddMonths(-2)); // 10 ngày nữa đủ 2 tháng
        DangNhap(tk);

        await Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Hexaxim.MaVaccine));

        var vaccine = Assert.Single(Assert.Single(await Service.LayCuaToiAsync()).DsVaccine);
        Assert.False(vaccine.DieuKien.DuocTiem);
        Assert.Equal(hoSo.NgaySinh.AddMonths(2), vaccine.DieuKien.NgaySomNhat);
    }

    [Fact]
    public async Task Them_HaiVaccinePhongTrungBenh_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-3));
        DangNhap(tk);
        await Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Hexaxim.MaVaccine));

        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, TimVaccine("Infanrix Hexa").MaVaccine)));
        Assert.Contains("phòng trùng bệnh", ex.Message);
    }

    [Fact]
    public async Task Them_VaccineDaCoPhieuDangChoTiem_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(), Vaxigrip);

        await Assert.ThrowsAsync<ConflictException>(() => Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Vaxigrip.MaVaccine)));
    }

    [Fact]
    public async Task Them_DaCoTrongGio_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Vaxigrip.MaVaccine));

        await Assert.ThrowsAsync<ConflictException>(() => Service.ThemAsync(new ThemVaoGioRequest(hoSo.MaHoSo, Vaxigrip.MaVaccine)));
    }

    [Fact]
    public async Task Them_HoSoCuaNguoiKhac_Bao404()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            Service.ThemAsync(new ThemVaoGioRequest(TimHoSo("Nguyễn Thị Lan").MaHoSo, Vaxigrip.MaVaccine)));
    }

    [Fact]
    public async Task Xoa_BoKhoiGio_XoaLanNuaBao404()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);

        await Service.XoaAsync(hoSo.MaHoSo, Vaxigrip.MaVaccine);

        Assert.False(await Db.DanhSachDangKy.AnyAsync(x => x.MaHoSo == hoSo.MaHoSo));
        await Assert.ThrowsAsync<NotFoundException>(() => Service.XoaAsync(hoSo.MaHoSo, Vaxigrip.MaVaccine));
    }
}
