using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Services.DanhMuc;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DanhMuc;

public class QuanLyKhungGioServiceTests : ServiceTestBase
{
    private readonly QuanLyKhungGioService _service;
    private static readonly DateOnly NgayMai = GioVietNam.Today.AddDays(1);

    public QuanLyKhungGioServiceTests(TestDatabase database) : base(database)
    {
        _service = new QuanLyKhungGioService(Db);
    }

    /// <summary>Mỗi test dùng cơ sở riêng để không đụng khung giờ của test khác.</summary>
    private async Task<string> TaoCoSoAsync(bool trangThai = true)
    {
        var coSo = new CoSoYTe { TenCoSo = $"Cơ sở {Guid.NewGuid():N}", DiaChi = "Đà Nẵng", MaPhuongXa = "20242", TrangThai = trangThai };
        Db.CoSoYTe.Add(coSo);
        await Db.SaveChangesAsync();
        return coSo.MaCoSo;
    }

    private static TaoKhungGioRequest Mot(string maCoSo, int gio, int soLuong = 10) =>
        new(maCoSo, NgayMai, new TimeOnly(gio, 0), new TimeOnly(gio + 1, 0), soLuong);

    [Fact]
    public async Task SinhHangLoat_BoQuaKhungDaCo()
    {
        var maCoSo = await TaoCoSoAsync();
        await _service.TaoAsync(Mot(maCoSo, 8));

        var kq = await _service.SinhHangLoatAsync(new SinhKhungGioRequest(
            maCoSo, NgayMai, NgayMai.AddDays(2), [new TimeOnly(8, 0), new TimeOnly(9, 0)], 60, 15, null));

        Assert.Equal(5, kq.SoDaTao);
        Assert.Equal(1, kq.SoBoQua);
        var ds = await _service.LayDanhSachAsync(new KhungGioQuery { MaCoSo = maCoSo, TuNgay = NgayMai, DenNgay = NgayMai.AddDays(2) });
        Assert.Equal(6, ds.Count);
        Assert.Equal(new TimeOnly(10, 0), ds.First(k => k.GioBatDau == new TimeOnly(9, 0)).GioKetThuc);
    }

    [Fact]
    public async Task SinhHangLoat_LocTheoThuTrongTuan()
    {
        var maCoSo = await TaoCoSoAsync();
        var thu = (int)NgayMai.DayOfWeek;

        var kq = await _service.SinhHangLoatAsync(new SinhKhungGioRequest(
            maCoSo, NgayMai, NgayMai.AddDays(13), [new TimeOnly(8, 0)], 30, 5, [thu]));

        Assert.Equal(2, kq.SoDaTao);
    }

    [Fact]
    public async Task SinhHangLoat_KhungChongNhau_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.SinhHangLoatAsync(new SinhKhungGioRequest(
            maCoSo, NgayMai, NgayMai, [new TimeOnly(8, 0), new TimeOnly(8, 30)], 60, 5, null)));
    }

    [Fact]
    public async Task SinhHangLoat_CoSoNgungHoatDong_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync(trangThai: false);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.SinhHangLoatAsync(new SinhKhungGioRequest(
            maCoSo, NgayMai, NgayMai, [new TimeOnly(8, 0)], 60, 5, null)));
    }

    [Fact]
    public async Task Tao_ChongLenKhungDaCo_BaoXungDot()
    {
        var maCoSo = await TaoCoSoAsync();
        await _service.TaoAsync(Mot(maCoSo, 8));

        var trung = new TaoKhungGioRequest(maCoSo, NgayMai, new TimeOnly(8, 30), new TimeOnly(9, 30), 10);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(trung));
    }

    [Fact]
    public async Task Tao_NgayDaQua_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(Mot(maCoSo, 8) with { Ngay = GioVietNam.Today.AddDays(-1) }));
    }

    [Fact]
    public async Task CapNhat_SucChuaNhoHonSoDaDat_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.TaoAsync(Mot(maCoSo, 8));
        await Db.KhungGio.Where(k => k.MaKhungGio == ma).ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, 4));
        Db.ChangeTracker.Clear();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(ma, new CapNhatKhungGioRequest(3)));
        await _service.CapNhatAsync(ma, new CapNhatKhungGioRequest(4));
        Assert.Equal(4, await Db.KhungGio.AsNoTracking().Where(k => k.MaKhungGio == ma).Select(k => k.SoLuongToiDa).FirstAsync());
    }

    [Fact]
    public async Task Xoa_DaCoNguoiDat_BaoXungDot_ChuaDat_XoaDuoc()
    {
        var maCoSo = await TaoCoSoAsync();
        var daDat = await _service.TaoAsync(Mot(maCoSo, 8));
        var trong = await _service.TaoAsync(Mot(maCoSo, 9));
        await Db.KhungGio.Where(k => k.MaKhungGio == daDat).ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, 1));
        Db.ChangeTracker.Clear();

        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(daDat));
        await _service.XoaAsync(trong);

        Assert.False(await Db.KhungGio.AnyAsync(k => k.MaKhungGio == trong));
    }

    [Fact]
    public async Task LayDanhSach_KhoangNgayQuaDai_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.LayDanhSachAsync(
            new KhungGioQuery { MaCoSo = maCoSo, TuNgay = NgayMai, DenNgay = NgayMai.AddDays(100) }));
    }
}
