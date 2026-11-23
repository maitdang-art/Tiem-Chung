using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class DatLichServiceTests(TestDatabase database) : DatLichTestBase(database)
{
    private DatLichService Service => new(Db, CurrentUser, HoSoService, RuleEngine, new ThongBaoService(Db, CurrentUser, Realtime));

    [Fact]
    public async Task LayCoSoConCho_ChiCoSoCoKhungGioTrong()
    {
        DangNhapNguoiDan();

        var ds = await Service.LayCoSoConChoAsync();

        var coSo = Assert.Single(ds, c => c.TenCoSo.StartsWith("Trung tâm Tiêm chủng Hải Châu"));
        // Dữ liệu mẫu có khung giờ từ hôm nay: hôm nay nếu còn khung chưa kết thúc, không thì ngày mai
        Assert.InRange(coSo.NgayTrongGanNhat, GioVietNam.Today, GioVietNam.Today.AddDays(1));
        Assert.DoesNotContain(ds, c => c.TenCoSo.StartsWith("Trạm Y tế")); // trạm y tế không có khung giờ dịch vụ
    }

    [Fact]
    public async Task LayKhungGio_MacDinhTuHomNay_BoKhungDaQua_TinhSoChoConLai()
    {
        DangNhapNguoiDan();
        var khungGio = await TaoKhungGioAsync(soNgayToi: 2, toiDa: 5, daDat: 5);

        var ds = await Service.LayKhungGioAsync(khungGio.MaCoSo, new KhungGioTrongQuery());

        var bayGio = TimeOnly.FromDateTime(GioVietNam.Now);
        Assert.All(ds, k => Assert.True(k.Ngay > GioVietNam.Today || (k.Ngay == GioVietNam.Today && k.GioKetThuc > bayGio)));
        Assert.Equal(0, Assert.Single(ds, k => k.MaKhungGio == khungGio.MaKhungGio).ConLai);
        Assert.Contains(ds, k => k.ConLai == 10);
    }

    [Fact]
    public async Task LayKhungGio_KhoangNgayQuaDai_BaoLoi()
    {
        DangNhapNguoiDan();
        var khungGio = await TaoKhungGioAsync();
        var query = new KhungGioTrongQuery { TuNgay = GioVietNam.Today.AddDays(1), DenNgay = GioVietNam.Today.AddDays(100) };

        await Assert.ThrowsAsync<BadRequestException>(() => Service.LayKhungGioAsync(khungGio.MaCoSo, query));
    }

    [Fact]
    public async Task DatLich_HopLe_TaoPhieuChoDuyet_GiuCho_XoaKhoiGio()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip, TyphimVi);
        var khungGio = await TaoKhungGioAsync(toiDa: 3);

        var kq = await Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine, TyphimVi.MaVaccine], khungGio.MaKhungGio));

        var phieu = await DocPhieuAsync(kq.MaPhieu);
        Assert.StartsWith("PDK-DV-", phieu.MaPhieu);
        Assert.Equal(phieu.MaPhieu, phieu.SoDon);
        Assert.Equal(TrangThaiPhieu.DaDatLich, phieu.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.ChuaThanhToan, phieu.TrangThaiThanhToan);
        Assert.Equal(Vaxigrip.Gia + TyphimVi.Gia, phieu.TongTien);
        Assert.Equal(khungGio.MaCoSo, phieu.MaCoSo);
        Assert.Null(phieu.MaDot);
        Assert.Equal(2, phieu.DsChiTietPhieuDangKy.Count);
        Assert.All(phieu.DsChiTietPhieuDangKy, c =>
        {
            Assert.Equal(1, c.MuiThu);
            Assert.Equal(TrangThaiChiTiet.ChoTiem, c.TrangThai);
        });
        Assert.Equal(Vaxigrip.Gia, phieu.DsChiTietPhieuDangKy.Single(c => c.MaVaccine == Vaxigrip.MaVaccine).DonGia);
        Assert.Equal(1, (await DocKhungGioAsync(khungGio.MaKhungGio)).SoLuongDaDat);
        Assert.False(await Db.DanhSachDangKy.AnyAsync(x => x.MaHoSo == hoSo.MaHoSo));
    }

    [Fact]
    public async Task DatLich_MotPhanGio_VaccineConLaiVanTrongGio()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip, TyphimVi);

        await Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], (await TaoKhungGioAsync()).MaKhungGio));

        var conLai = await Db.DanhSachDangKy.Where(x => x.MaHoSo == hoSo.MaHoSo).Select(x => x.MaVaccine).ToListAsync();
        Assert.Equal([TyphimVi.MaVaccine], conLai);
    }

    [Fact]
    public async Task DatLich_KhungGioDaDay_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);
        var khungGio = await TaoKhungGioAsync(toiDa: 2, daDat: 2);

        await Assert.ThrowsAsync<ConflictException>(() =>
            Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], khungGio.MaKhungGio)));
        Assert.True(await Db.DanhSachDangKy.AnyAsync(x => x.MaHoSo == hoSo.MaHoSo));
    }

    [Fact]
    public async Task DatLich_HaiNguoiCungDatChoCuoiCung_ChiMotNguoiDuoc()
    {
        var khungGio = await TaoKhungGioAsync(toiDa: 1);
        var nguoi1 = await TaoNguoiDanMoiAsync();
        var nguoi2 = await TaoNguoiDanMoiAsync();
        await ThemVaoGioAsync(nguoi1.HoSo, Vaxigrip);
        await ThemVaoGioAsync(nguoi2.HoSo, Vaxigrip);

        // Mỗi người một DbContext riêng như hai request song song
        async Task<bool> DatAsync(TaiKhoan tk, HoSoBenhNhan hoSo)
        {
            await using var db = Database.CreateContext();
            var user = new FakeCurrentUser();
            user.DangNhap(tk.MaTaiKhoan, VaiTros.NguoiDan);
            var ruleEngine = new LichTiemRuleEngine(db);
            var service = new DatLichService(db, user, new HoSoService(db, user, ruleEngine), ruleEngine, new ThongBaoService(db, user, new FakeRealtimeNotifier()));
            try
            {
                await service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], khungGio.MaKhungGio));
                return true;
            }
            catch (ConflictException)
            {
                return false;
            }
        }

        var ketQua = await Task.WhenAll(DatAsync(nguoi1.TaiKhoan, nguoi1.HoSo), DatAsync(nguoi2.TaiKhoan, nguoi2.HoSo));

        Assert.Equal(1, ketQua.Count(x => x));
        Assert.Equal(1, (await DocKhungGioAsync(khungGio.MaKhungGio)).SoLuongDaDat);
        Assert.Equal(1, await Db.PhieuDangKy.CountAsync(p => p.MaKhungGio == khungGio.MaKhungGio));
    }

    [Fact]
    public async Task DatLich_NgayHenTruocNgayDuTuoi_RuleEngineTuChoi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddDays(10).AddMonths(-2)); // 10 ngày nữa đủ 2 tháng
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Hexaxim);
        var khungGio = await TaoKhungGioAsync(soNgayToi: 2);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Hexaxim.MaVaccine], khungGio.MaKhungGio)));
        Assert.Contains("Chưa đủ tuổi", ex.Message);
        Assert.Equal(0, (await DocKhungGioAsync(khungGio.MaKhungGio)).SoLuongDaDat);
    }

    [Fact]
    public async Task DatLich_KhungGioHomNayChuaKetThuc_DatDuoc()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);
        var khungGio = await TaoKhungGioAsync(soNgayToi: 0, gioBatDau: new TimeOnly(0, 0), gioKetThuc: new TimeOnly(23, 59));

        var kq = await Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], khungGio.MaKhungGio));

        Assert.StartsWith("PDK-DV-", kq.MaPhieu);
    }

    [Fact]
    public async Task DatLich_KhungGioDaQua_BaoLoi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);
        var homQua = await TaoKhungGioAsync(soNgayToi: -1);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], homQua.MaKhungGio)));
    }

    [Fact]
    public async Task DatLich_VaccineKhongCoTrongGio_BaoLoi()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);
        var khungGio = await TaoKhungGioAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => Service.DatLichAsync(
            new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine, TyphimVi.MaVaccine], khungGio.MaKhungGio)));
    }

    [Fact]
    public async Task DatLich_HoSoCuaNguoiKhac_Bao404()
    {
        var (_, hoSoKhac) = await TaoNguoiDanMoiAsync();
        await ThemVaoGioAsync(hoSoKhac, Vaxigrip);
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        var khungGio = await TaoKhungGioAsync();

        await Assert.ThrowsAsync<NotFoundException>(() => Service.DatLichAsync(
            new DatLichRequest(hoSoKhac.MaHoSo, [Vaxigrip.MaVaccine], khungGio.MaKhungGio)));
    }

    [Fact]
    public async Task DatLich_HopLe_BaoChoLeTanCuaCoSo()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        await ThemVaoGioAsync(hoSo, Vaxigrip);
        var khungGio = await TaoKhungGioAsync();

        var kq = await Service.DatLichAsync(new DatLichRequest(hoSo.MaHoSo, [Vaxigrip.MaVaccine], khungGio.MaKhungGio));

        Assert.True(await Db.ThongBao.AnyAsync(t =>
            t.MaNguoiNhan == LeTanMau.MaTaiKhoan && t.MaPhieu == kq.MaPhieu && t.LoaiThongBao == LoaiThongBao.PhieuMoi));
    }
}
