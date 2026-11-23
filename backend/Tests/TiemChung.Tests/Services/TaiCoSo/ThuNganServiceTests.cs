using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TaiCoSo;

public class ThuNganServiceTests : TaiCoSoTestBase
{
    private readonly ThuNganService _service;

    public ThuNganServiceTests(TestDatabase database) : base(database)
    {
        _service = new ThuNganService(Db, CurrentUser);
    }

    [Fact]
    public async Task ThuTien_PhieuChuaThanhToan_TaoThanhToanVaDaThanhToan()
    {
        var v = await TaoVaccineAsync(gia: 450_000);
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoKham);
        DangNhap(LeTanMau);

        var ma = await _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.TienMat, null));

        var tt = await Db.ThanhToan.AsNoTracking().SingleAsync(t => t.MaThanhToan == ma);
        Assert.Equal(450_000, tt.SoTien);
        Assert.Equal(TrangThaiThanhToan.ThanhCong, tt.TrangThai);
        Assert.Equal(LeTanMau.MaTaiKhoan, tt.MaNguoiThu);
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }

    [Fact]
    public async Task ThuTien_KhongThuMuiBiTamHoan()
    {
        var phieu = await TaoPhieuDichVuAsync(
            [await TaoVaccineAsync(gia: 300_000), await TaoVaccineAsync(gia: 200_000)], TrangThaiPhieu.ChoTiem);
        var chiTietTamHoan = phieu.DsChiTietPhieuDangKy.First(c => c.DonGia == 200_000).MaChiTiet;
        await Db.ChiTietPhieuDangKy.Where(c => c.MaChiTiet == chiTietTamHoan)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.TrangThai, TrangThaiChiTiet.TamHoan));
        DangNhap(LeTanMau);

        var ma = await _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.The, "POS-1"));

        Assert.Equal(300_000, (await Db.ThanhToan.AsNoTracking().SingleAsync(t => t.MaThanhToan == ma)).SoTien);
    }

    [Fact]
    public async Task ThuTien_PhieuDaThanhToan_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham, daThanhToan: true);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.TienMat, null)));
    }

    [Fact]
    public async Task ThuTien_PhieuTcmr_BaoXungDot()
    {
        var phieu = await TaoPhieuTcmrAsync([await TaoVaccineAsync(tcmr: true)]);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.TienMat, null)));
    }

    [Fact]
    public async Task ThuTien_PhieuCoSoKhac_Bao404()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(LeTanThanhKhe);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.TienMat, null)));
    }

    [Fact]
    public void TachThue_GiaDaGomThue5PhanTram()
    {
        var (truocThue, tienThue) = ThueHoaDon.TachThue(1_050_000, ThueHoaDon.ThueSuatMacDinh);

        Assert.Equal(1_000_000, truocThue);
        Assert.Equal(50_000, tienThue);
    }

    [Fact]
    public async Task LapHoaDon_TinhTuCacMuiDaTiem()
    {
        var phieu = await TaoPhieuDichVuAsync(
            [await TaoVaccineAsync(gia: 630_000), await TaoVaccineAsync(gia: 420_000), await TaoVaccineAsync(gia: 999_000)],
            TrangThaiPhieu.HoanThanh, TrangThaiChiTiet.DaTiem, daThanhToan: true);
        var khongTiem = phieu.DsChiTietPhieuDangKy.First(c => c.DonGia == 999_000).MaChiTiet;
        await Db.ChiTietPhieuDangKy.Where(c => c.MaChiTiet == khongTiem)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.TrangThai, TrangThaiChiTiet.ChongChiDinh));
        DangNhap(LeTanMau);

        var hd = await _service.LapHoaDonAsync(phieu.MaPhieu, new LapHoaDonRequest());

        Assert.StartsWith("HD", hd.SoHoaDon);
        Assert.Equal(2, hd.ChiTiet.Count);
        Assert.Equal(1_050_000, hd.TongThanhToan);
        Assert.Equal(1_000_000, hd.TongTienTruocThue);
        Assert.Equal(50_000, hd.TienThue);
        Assert.Equal(5, hd.ThueSuat);
        Assert.Equal(PhuongThucThanhToan.VnPay, hd.PhuongThucThanhToan);
        Assert.Equal(hd.SoHoaDon, (await _service.LayHoaDonAsync(phieu.MaPhieu)).SoHoaDon);
    }

    [Fact]
    public async Task LapHoaDon_LanThuHai_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.HoanThanh, TrangThaiChiTiet.DaTiem, daThanhToan: true);
        DangNhap(LeTanMau);
        await _service.LapHoaDonAsync(phieu.MaPhieu, new LapHoaDonRequest());

        await Assert.ThrowsAsync<ConflictException>(() => _service.LapHoaDonAsync(phieu.MaPhieu, new LapHoaDonRequest()));
    }

    [Fact]
    public async Task LapHoaDon_PhieuChuaHoanThanh_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DaTiem, daThanhToan: true);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.LapHoaDonAsync(phieu.MaPhieu, new LapHoaDonRequest()));
    }

    [Fact]
    public async Task LayHoaDon_ChuaLap_Bao404()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.HoanThanh, TrangThaiChiTiet.DaTiem, daThanhToan: true);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayHoaDonAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task ThuTien_PhieuChuaCheckIn_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDatLich);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.ThuTienAsync(phieu.MaPhieu, new ThuTienRequest(PhuongThucThanhToan.TienMat, null)));
    }
}
