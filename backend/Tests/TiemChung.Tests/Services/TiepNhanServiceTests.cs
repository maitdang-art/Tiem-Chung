using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Services;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class TiepNhanServiceTests : TaiCoSoTestBase
{
    private readonly TiepNhanService _service;

    public TiepNhanServiceTests(TestDatabase database) : base(database)
    {
        _service = new TiepNhanService(Db, CurrentUser, TaoThongBaoService());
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
        Assert.Equal(1, dem[TrangThaiPhieu.ChoDuyet]);
    }

    [Fact]
    public async Task Duyet_ChoDuyet_ChuyenDaDuyetVaBaoNguoiDat()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanMau);

        await _service.DuyetAsync(phieu.MaPhieu);

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.DaDuyet, sau.TrangThai);
        Assert.Equal(LeTanMau.MaTaiKhoan, sau.MaNguoiDuyet);
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.MaNguoiNhan == phieu.MaTaiKhoan
                                                    && t.LoaiThongBao == LoaiThongBao.KetQuaDuyet));
    }

    [Fact]
    public async Task Duyet_PhieuDaDuyet_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDuyet);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.DuyetAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task Duyet_PhieuCoSoKhac_Bao404()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanThanhKhe);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DuyetAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task NhanVienChuaGanCoSo_Bao403()
    {
        CurrentUser.DangNhap("KHONG-TON-TAI", VaiTros.LeTanThuNgan);

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.DanhSachAsync(new PhieuTaiCoSoQuery()));
    }

    [Fact]
    public async Task TuChoi_PhieuDaThanhToanTrucTuyen_HoanTienVaTraChoKhungGio()
    {
        var v = await TaoVaccineAsync(gia: 700_000);
        var phieu = await TaoPhieuDichVuAsync([v], daThanhToan: true);
        DangNhap(LeTanMau);

        await _service.TuChoiAsync(phieu.MaPhieu, new TuChoiPhieuRequest("Hết vaccine"));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.TuChoi, sau.TrangThai);
        Assert.Equal("Hết vaccine", sau.LyDo);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, sau.TrangThaiThanhToan);
        var tt = Assert.Single(sau.DsThanhToan);
        Assert.Equal(TrangThaiThanhToan.DaHoanTien, tt.TrangThai);
        Assert.Equal(700_000, tt.SoTienHoan);
        Assert.Equal(0, sau.KhungGio!.SoLuongDaDat);
        Assert.All(sau.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.LoaiThongBao == LoaiThongBao.KetQuaDuyet));
    }

    [Fact]
    public async Task TuChoi_PhieuDaCheckIn_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TuChoiAsync(phieu.MaPhieu, new TuChoiPhieuRequest("x")));
    }

    [Fact]
    public async Task CheckIn_PhieuChoDuyet_TuDuyetVaChuyenChoKham()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanMau);

        await _service.CheckInAsync(phieu.MaPhieu);

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.ChoKham, sau.TrangThai);
        Assert.Equal(LeTanMau.MaTaiKhoan, sau.MaNguoiDuyet);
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
    public async Task CheckIn_KhongPhaiNgayHen_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDuyet, ngay: GioVietNam.Today.AddDays(2));
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CheckInAsync(phieu.MaPhieu));
    }

    [Fact]
    public async Task YeuCauBoSung_PhieuChoDuyet_ChuyenTrangThaiVaBaoNguoiDan()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()]);
        DangNhap(LeTanMau);

        await _service.YeuCauBoSungAsync(phieu.MaPhieu, new TuChoiPhieuRequest("Đổi sang buổi sáng"));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.YeuCauBoSung, sau.TrangThai);
        Assert.Equal("Đổi sang buổi sáng", sau.LyDo);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.TaiKhoan(phieu.MaTaiKhoan));
    }

    [Fact]
    public async Task YeuCauBoSung_PhieuDaDuyet_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDuyet);
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.YeuCauBoSungAsync(phieu.MaPhieu, new TuChoiPhieuRequest("Thiếu thông tin")));
    }
}
