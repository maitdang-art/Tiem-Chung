using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class PhieuCuaToiServiceTests(TestDatabase database) : DatLichTestBase(database)
{
    private PhieuCuaToiService Service => new(Db, CurrentUser, RuleEngine, new ThongBaoService(Db, CurrentUser, Realtime));

    [Fact]
    public async Task LayDanhSach_ChiPhieuCuaMinh_LocTheoTrangThaiVaHoSo()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var khungGio = await TaoKhungGioAsync();
        var choDuyet = await TaoPhieuDichVuAsync(hoSo, khungGio, Vaxigrip);
        await TaoPhieuDichVuAsync(hoSo, khungGio, TyphimVi, TrangThaiPhieu.DaHuy);
        var (_, hoSoKhac) = await TaoNguoiDanMoiAsync();
        await TaoPhieuDichVuAsync(hoSoKhac, khungGio, Vaxigrip);
        DangNhap(tk);

        var tatCa = await Service.LayDanhSachAsync(new PhieuCuaToiQuery());
        var loc = await Service.LayDanhSachAsync(new PhieuCuaToiQuery { TrangThai = TrangThaiPhieu.DaDatLich, MaHoSo = hoSo.MaHoSo });

        Assert.Equal(2, tatCa.TotalCount);
        var phieu = Assert.Single(loc.Data);
        Assert.Equal(choDuyet.MaPhieu, phieu.MaPhieu);
        Assert.Equal(khungGio.Ngay, phieu.LichHen.TuNgay);
        Assert.Equal(khungGio.GioBatDau, phieu.LichHen.GioBatDau);
        Assert.Equal([Vaxigrip.TenVaccine], phieu.DsTenVaccine);
    }

    [Fact]
    public async Task LayDanhSachVaChiTiet_PhieuTcmr_HienThiDotTiemMienPhi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieuTcmr = await TaoPhieuTcmrAsync(hoSo);
        var dot = await Db.DotTiemChung.FindAsync(phieuTcmr.MaDot);
        DangNhap(tk);

        var item = Assert.Single((await Service.LayDanhSachAsync(new PhieuCuaToiQuery())).Data);
        var chiTiet = await Service.LayChiTietAsync(phieuTcmr.MaPhieu);

        Assert.Equal(dot!.TenDot, item.LichHen.TenDot);
        Assert.Equal(dot.NgayBatDau, item.LichHen.TuNgay);
        Assert.Null(item.LichHen.MaKhungGio);
        Assert.Equal(0, item.TongTien);
        Assert.Equal(TrangThaiThanhToanPhieu.MienPhi, chiTiet.TrangThaiThanhToan);
        Assert.False(chiTiet.DuocThanhToan);
        Assert.True(chiTiet.DuocHuy);
        Assert.Empty(chiTiet.DsThanhToan);
    }

    [Fact]
    public async Task LayChiTiet_PhieuDichVuChuaThanhToan_DuocHuyVaThanhToan_CoKetQuaKham()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(), Vaxigrip);
        Db.KhamSangLoc.Add(new KhamSangLoc
        {
            MaPhieu = phieu.MaPhieu, MaBacSi = BacSiMau.MaTaiKhoan, NhietDo = 36.8m, KetLuan = KetLuanKham.DuDieuKien,
            CamKetTiem = true, ThoiGianKham = DateTime.UtcNow,
        });
        await Db.SaveChangesAsync();
        DangNhap(tk);

        var chiTiet = await Service.LayChiTietAsync(phieu.MaPhieu);

        Assert.True(chiTiet.DuocHuy);
        Assert.True(chiTiet.DuocThanhToan);
        Assert.Equal(hoSo.HoTen, chiTiet.NguoiTiem.HoTen);
        Assert.Equal(Vaxigrip.TenVaccine, Assert.Single(chiTiet.DsChiTiet).TenVaccine);
        Assert.Equal(KetLuanKham.DuDieuKien, chiTiet.KhamSangLoc!.KetLuan);
        Assert.Equal(BacSiMau.HoTen, chiTiet.KhamSangLoc.TenBacSi);
    }

    [Fact]
    public async Task LayChiTiet_PhieuCuaNguoiKhac_Bao404()
    {
        var (_, hoSoKhac) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSoKhac, await TaoKhungGioAsync(), Vaxigrip);
        DangNhapNguoiDan();

        await Assert.ThrowsAsync<NotFoundException>(() => Service.LayChiTietAsync(phieu.MaPhieu));
        await Assert.ThrowsAsync<NotFoundException>(() => Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận")));
    }

    [Fact]
    public async Task Huy_PhieuChoDuyet_TraChoKhungGio_HuyCacMui()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var khungGio = await TaoKhungGioAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, khungGio, Vaxigrip);
        DangNhap(tk);

        await Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("  Bận việc gia đình "));

        var daHuy = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.DaHuy, daHuy.TrangThai);
        Assert.Equal("Bận việc gia đình", daHuy.LyDo);
        Assert.Equal(TrangThaiThanhToanPhieu.ChuaThanhToan, daHuy.TrangThaiThanhToan);
        Assert.All(daHuy.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        Assert.Equal(0, (await DocKhungGioAsync(khungGio.MaKhungGio)).SoLuongDaDat);
    }

    [Fact]
    public async Task Huy_PhieuDaThanhToanOnline_GhiNhanHoanTien()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(
            hoSo, await TaoKhungGioAsync(), Vaxigrip, TrangThaiPhieu.DaDatLich, TrangThaiThanhToanPhieu.DaThanhToan);
        Db.ThanhToan.Add(new ThanhToan
        {
            MaPhieu = phieu.MaPhieu, PhuongThuc = PhuongThucThanhToan.VnPay, SoTien = phieu.TongTien, MaGiaoDich = "14000001",
            TrangThai = TrangThaiThanhToan.ThanhCong, NgayThanhToan = DateTime.UtcNow,
        });
        await Db.SaveChangesAsync();
        DangNhap(tk);

        await Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Đổi kế hoạch"));

        var daHuy = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, daHuy.TrangThaiThanhToan);
        var thanhToan = Assert.Single(daHuy.DsThanhToan);
        Assert.Equal(TrangThaiThanhToan.DaHoanTien, thanhToan.TrangThai);
        Assert.Equal(phieu.TongTien, thanhToan.SoTienHoan);
    }

    [Fact]
    public async Task Huy_PhieuDaCheckIn_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(), Vaxigrip, TrangThaiPhieu.ChoKham);
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận")));
    }

    [Fact]
    public async Task Huy_PhieuHenHomNayChuaDen_HuyDuoc()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(soNgayToi: 0), Vaxigrip);
        DangNhap(tk);

        await Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận"));

        Assert.Equal(TrangThaiPhieu.DaHuy, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai);
    }

    [Fact]
    public async Task Huy_PhieuHenHomQua_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(soNgayToi: -1), Vaxigrip);
        DangNhap(tk);

        var ex = await Assert.ThrowsAsync<ConflictException>(() => Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận")));
        Assert.Contains("đã qua", ex.Message);
    }

    [Fact]
    public async Task Huy_HaiLan_LanSauBaoXungDot_KhongTraChoHaiLan()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var khungGio = await TaoKhungGioAsync(daDat: 1);
        var phieu = await TaoPhieuDichVuAsync(hoSo, khungGio, Vaxigrip);
        DangNhap(tk);

        await Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận"));
        await Assert.ThrowsAsync<ConflictException>(() => Service.HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Bận")));

        Assert.Equal(1, (await DocKhungGioAsync(khungGio.MaKhungGio)).SoLuongDaDat);
    }

    [Fact]
    public async Task DoiLichHen_PhieuDaDatLich_DoiKhungGioVaGiuTrangThai()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));
        var cu = await TaoKhungGioAsync(3);
        var moi = await TaoKhungGioAsync(5);
        var phieu = await TaoPhieuDichVuAsync(hoSo, cu, Vaxigrip, TrangThaiPhieu.DaDatLich);
        DangNhap(tk);

        await Service.DoiLichHenAsync(phieu.MaPhieu, new DoiLichHenRequest(moi.MaKhungGio));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.DaDatLich, sau.TrangThai);
        Assert.Equal(moi.MaKhungGio, sau.MaKhungGio);
        Assert.Null(sau.LyDo);
        Assert.Equal(0, (await DocKhungGioAsync(cu.MaKhungGio)).SoLuongDaDat);
        Assert.Equal(1, (await DocKhungGioAsync(moi.MaKhungGio)).SoLuongDaDat);
    }

    [Fact]
    public async Task DoiLichHen_PhieuDaCheckIn_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(3), Vaxigrip, TrangThaiPhieu.ChoKham);
        var moi = await TaoKhungGioAsync(5);
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => Service.DoiLichHenAsync(phieu.MaPhieu, new DoiLichHenRequest(moi.MaKhungGio)));
    }

    [Fact]
    public async Task DoiLichHen_KhungGioDay_BaoXungDotVaGiuNguyenPhieu()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));
        var cu = await TaoKhungGioAsync(3);
        var phieu = await TaoPhieuDichVuAsync(hoSo, cu, Vaxigrip);
        var day = await TaoKhungGioAsync(5, toiDa: 1, daDat: 1);
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => Service.DoiLichHenAsync(phieu.MaPhieu, new DoiLichHenRequest(day.MaKhungGio)));
        Assert.Equal(cu.MaKhungGio, (await DocPhieuAsync(phieu.MaPhieu)).MaKhungGio);
    }
}
