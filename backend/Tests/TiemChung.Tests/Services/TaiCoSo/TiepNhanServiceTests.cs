using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TaiCoSo;

public class TiepNhanServiceTests : TaiCoSoTestBase
{
    private readonly TiepNhanService _service;

    public TiepNhanServiceTests(TestDatabase database) : base(database)
    {
        var ruleEngine = new LichTiemRuleEngine(Db);
        var dangKyTcmr = new DangKyTcmrService(Db, CurrentUser, new HoSoService(Db, CurrentUser, ruleEngine),
            new DieuKienTcmrService(ruleEngine));
        _service = new TiepNhanService(Db, CurrentUser, TaoThongBaoService(), ruleEngine, dangKyTcmr);
    }

    [Fact]
    public async Task DanhSach_ChiTraPhieuCuaCoSoMinhTheoNgay()
    {
        var v = await TaoVaccineAsync();
        var homNay = await TaoPhieuDichVuAsync([v]);
        var ngayMai = await TaoPhieuDichVuAsync([v], ngay: GioVietNam.Today.AddDays(1));
        var coSoKhac = await TaoPhieuDichVuAsync([v], maCoSo: LeTanThanhKhe.MaCoSo);
        DangNhap(LeTanMau);

        var ds = await _service.DanhSachAsync(new PhieuTaiCoSoQuery { Ngay = GioVietNam.Today, PerPage = 100 });

        Assert.Contains(ds.Data, p => p.MaPhieu == homNay.MaPhieu);
        Assert.DoesNotContain(ds.Data, p => p.MaPhieu == ngayMai.MaPhieu || p.MaPhieu == coSoKhac.MaPhieu);
        var phieu = ds.Data.Single(p => p.MaPhieu == homNay.MaPhieu);
        Assert.Equal(LoaiChuongTrinh.DichVu, phieu.LoaiPhieu);
        Assert.Equal(v.Gia, phieu.SoTienPhaiTra);
        Assert.Single(phieu.ChiTiet);
    }

    [Fact]
    public async Task DanhSach_TimTheoSoDonVaLocTrangThai()
    {
        var v = await TaoVaccineAsync();
        var phieu = await TaoPhieuDichVuAsync([v]);
        DangNhap(LeTanMau);

        var theoSoDon = await _service.DanhSachAsync(new PhieuTaiCoSoQuery { Filter = phieu.SoDon.ToLower() });
        var sai = await _service.DanhSachAsync(new PhieuTaiCoSoQuery { Filter = phieu.SoDon, TrangThai = TrangThaiPhieu.HoanThanh });
        var dem = await _service.DemTheoTrangThaiAsync(null, phieu.SoDon);

        Assert.Equal(phieu.MaPhieu, Assert.Single(theoSoDon.Data).MaPhieu);
        Assert.Empty(sai.Data);
        Assert.Equal(1, dem[TrangThaiPhieu.DaDatLich]);
    }

    [Fact]
    public async Task NhanVienChuaGanCoSo_Bao403()
    {
        CurrentUser.DangNhap("KHONG-TON-TAI", VaiTros.LeTanThuNgan);

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.DanhSachAsync(new PhieuTaiCoSoQuery()));
    }

    [Fact]
    public async Task Huy_PhieuDaThanhToanTrucTuyen_HoanTienVaTraChoKhungGio()
    {
        var v = await TaoVaccineAsync(gia: 700_000);
        var phieu = await TaoPhieuDichVuAsync([v], daThanhToan: true);
        DangNhap(LeTanMau);

        await _service.HuyAsync(phieu.MaPhieu, new HuyPhieuTaiCoSoRequest("Khách báo không đến được"));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.DaHuy, sau.TrangThai);
        Assert.Equal("Khách báo không đến được", sau.LyDo);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, sau.TrangThaiThanhToan);
        var tt = Assert.Single(sau.DsThanhToan);
        Assert.Equal(TrangThaiThanhToan.DaHoanTien, tt.TrangThai);
        Assert.Equal(700_000, tt.SoTienHoan);
        Assert.Equal(0, sau.KhungGio!.SoLuongDaDat);
        Assert.All(sau.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.MaNguoiNhan == phieu.MaTaiKhoan));
    }

    [Fact]
    public async Task Huy_PhieuDaCheckIn_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.HuyAsync(phieu.MaPhieu, new HuyPhieuTaiCoSoRequest("x")));
    }

    [Fact]
    public async Task Huy_PhieuCoSoKhac_Bao404()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanThanhKhe);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.HuyAsync(phieu.MaPhieu, new HuyPhieuTaiCoSoRequest("x")));
    }

    [Fact]
    public async Task CheckIn_PhieuDaDatLich_ChuyenChoKhamVaGhiNguoiTiepNhan()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanMau);

        await _service.CheckInAsync(phieu.MaPhieu);

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.ChoKham, sau.TrangThai);
        Assert.Equal(LeTanMau.MaTaiKhoan, sau.MaNguoiTiepNhan);
    }

    [Fact]
    public async Task CheckIn_PhieuTcmrTrongDot_ChuyenChoKham()
    {
        var phieu = await TaoPhieuTcmrAsync([await TaoVaccineAsync(tcmr: true)]);
        DangNhap(LeTanMau);

        await _service.CheckInAsync(phieu.MaPhieu);

        Assert.Equal(TrangThaiPhieu.ChoKham, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai);
    }

    [Fact]
    public async Task CheckIn_DotDangTamDung_BaoXungDot()
    {
        var phieu = await TaoPhieuTcmrAsync([await TaoVaccineAsync(tcmr: true)]);
        await Db.DotTiemChung.Where(d => d.MaDot == phieu.MaDot)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.TrangThai, TrangThaiDot.TamDung));
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CheckInAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task CheckIn_KhongPhaiNgayHen_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDatLich, ngay: GioVietNam.Today.AddDays(2));
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CheckInAsync(phieu.MaPhieu));
    }

    // ---------------- Đăng ký tại quầy ----------------

    private static TaoHoSoTaiQuayRequest HoSoVangLai(string? soDinhDanh = null) => new(
        "Khách vãng lai", new DateOnly(1995, 3, 10), GioiTinh.Nu, soDinhDanh, "Khách vãng lai", "0912345678", null, null, null);

    private async Task<KhungGio> TaoKhungGioHomNayAsync()
    {
        var kg = new KhungGio
        {
            MaCoSo = CoSoHaiChau, Ngay = GioVietNam.Today, GioBatDau = new TimeOnly(0, 0), GioKetThuc = new TimeOnly(23, 59),
            SoLuongToiDa = 5, SoLuongDaDat = 0,
        };
        Db.KhungGio.Add(kg);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return kg;
    }

    [Fact]
    public async Task TaoHoSoTaiQuay_KhongCanTaiKhoan_CoMaLienKet()
    {
        DangNhap(LeTanMau);

        var hoSo = await _service.TaoHoSoTaiQuayAsync(HoSoVangLai());

        var luu = await Db.HoSoBenhNhan.AsNoTracking().FirstAsync(h => h.MaHoSo == hoSo.MaHoSo);
        Assert.Null(luu.MaTaiKhoan);
        Assert.Equal("0912345678", luu.SdtNguoiLienHe);
        Assert.Matches("^[A-Z0-9]{8}$", luu.MaLienKet!);
    }

    [Fact]
    public async Task TaoHoSoTaiQuay_TrungSoDinhDanh_BaoXungDot()
    {
        var soDinhDanh = $"0480{Random.Shared.Next(10_000_000, 99_999_999)}";
        DangNhap(LeTanMau);
        await _service.TaoHoSoTaiQuayAsync(HoSoVangLai(soDinhDanh));

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoHoSoTaiQuayAsync(HoSoVangLai(soDinhDanh)));
    }

    [Fact]
    public async Task DangKyTaiQuay_VaccineDichVu_PhieuChoKhamGiuChoKhungGioHomNay()
    {
        var v = await TaoVaccineAsync(gia: 300_000);
        var kg = await TaoKhungGioHomNayAsync();
        DangNhap(LeTanMau);
        var hoSo = await _service.TaoHoSoTaiQuayAsync(HoSoVangLai());

        var kq = await _service.DangKyTaiQuayAsync(new DangKyTaiQuayRequest(hoSo.MaHoSo, [v.MaVaccine], kg.MaKhungGio));

        var phieu = await DocPhieuAsync(kq.MaPhieu);
        Assert.Equal(TrangThaiPhieu.ChoKham, phieu.TrangThai);
        Assert.Null(phieu.MaTaiKhoan);
        Assert.Equal(LeTanMau.MaTaiKhoan, phieu.MaNguoiTiepNhan);
        Assert.Equal(TrangThaiThanhToanPhieu.ChuaThanhToan, phieu.TrangThaiThanhToan);
        Assert.Equal(300_000, kq.TongTien);
        Assert.NotNull(kq.MaLienKet);
        Assert.Equal(1, phieu.KhungGio!.SoLuongDaDat);
        // Phiếu tại quầy vẫn hiện trong hàng chờ của cơ sở (tên/SĐT là của người liên hệ)
        var hangCho = await _service.LayAsync(kq.MaPhieu);
        Assert.Equal("0912345678", hangCho.SdtNguoiDat);
    }

    [Fact]
    public async Task DangKyTaiQuay_TronVaccineTcmrVaDichVu_BaoLoi()
    {
        var dichVu = await TaoVaccineAsync();
        var tcmr = await TaoVaccineAsync(tcmr: true);
        DangNhap(LeTanMau);
        var hoSo = await _service.TaoHoSoTaiQuayAsync(HoSoVangLai());

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.DangKyTaiQuayAsync(new DangKyTaiQuayRequest(hoSo.MaHoSo, [dichVu.MaVaccine, tcmr.MaVaccine], null)));
    }

    [Fact]
    public async Task DangKyTaiQuay_DaCoPhieuDangChoCungVaccine_BaoXungDot()
    {
        var v = await TaoVaccineAsync();
        var kg = await TaoKhungGioHomNayAsync();
        DangNhap(LeTanMau);
        var hoSo = await _service.TaoHoSoTaiQuayAsync(HoSoVangLai());
        await _service.DangKyTaiQuayAsync(new DangKyTaiQuayRequest(hoSo.MaHoSo, [v.MaVaccine], kg.MaKhungGio));

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.DangKyTaiQuayAsync(new DangKyTaiQuayRequest(hoSo.MaHoSo, [v.MaVaccine], kg.MaKhungGio)));
    }

    [Fact]
    public async Task DangKyTaiQuay_KhungGioNgayKhac_BaoLoi()
    {
        var v = await TaoVaccineAsync();
        var kgNgayMai = new KhungGio
        {
            MaCoSo = CoSoHaiChau, Ngay = GioVietNam.Today.AddDays(1), GioBatDau = new TimeOnly(8, 0), GioKetThuc = new TimeOnly(9, 0),
            SoLuongToiDa = 5,
        };
        Db.KhungGio.Add(kgNgayMai);
        await Db.SaveChangesAsync();
        DangNhap(LeTanMau);
        var hoSo = await _service.TaoHoSoTaiQuayAsync(HoSoVangLai());

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.DangKyTaiQuayAsync(new DangKyTaiQuayRequest(hoSo.MaHoSo, [v.MaVaccine], kgNgayMai.MaKhungGio)));
    }
}
