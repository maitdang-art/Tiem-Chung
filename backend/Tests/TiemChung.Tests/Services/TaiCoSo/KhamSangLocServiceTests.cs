using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TaiCoSo;

public class KhamSangLocServiceTests : TaiCoSoTestBase
{
    private readonly KhamSangLocService _service;

    public KhamSangLocServiceTests(TestDatabase database) : base(database)
    {
        var ruleEngine = new LichTiemRuleEngine(Db);
        _service = new KhamSangLocService(Db, CurrentUser, ruleEngine, new HoSoService(Db, CurrentUser, ruleEngine), TaoThongBaoService());
    }

    private static KhamSangLocRequest Kham(
        PhieuDangKy phieu, string chiDinh = TrangThaiChiTiet.DuocChiDinh, string ketLuan = KetLuanKham.DuDieuKien,
        decimal nhietDo = 36.8m, bool camKet = true) =>
        new(12.5m, nhietDo, "100/60", 110, "Tim phổi bình thường", ketLuan, camKet, false, null,
            phieu.DsChiTietPhieuDangKy.Select(c => new ChiDinhMuiRequest(c.MaChiTiet, chiDinh)).ToList());

    [Fact]
    public async Task HangCho_ChiPhieuChoKhamTaiCoSoMinh()
    {
        var v = await TaoVaccineAsync();
        var choKham = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoKham);
        var chuaCheckIn = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.DaDatLich);
        var coSoKhac = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoKham, maCoSo: LeTanThanhKhe.MaCoSo);
        DangNhap(BacSiMau);

        var ds = await _service.HangChoAsync(null);

        Assert.Contains(ds, p => p.MaPhieu == choKham.MaPhieu);
        Assert.DoesNotContain(ds, p => p.MaPhieu == chuaCheckIn.MaPhieu || p.MaPhieu == coSoKhac.MaPhieu);
    }

    [Fact]
    public async Task Lay_CoHoSoVaKetQuaRuleEngineTungMui()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync(doTuoiTu: 1200)], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        var kq = await _service.LayAsync(phieu.MaPhieu);

        Assert.Equal(phieu.MaHoSo, kq.HoSo.MaHoSo);
        Assert.Empty(kq.SoTiem);
        var kiemTra = Assert.Single(kq.KiemTra);
        Assert.False(kiemTra.KetQua.DuocTiem); // hồ sơ test sinh năm 2000, vaccine từ 100 tuổi
    }

    [Fact]
    public async Task Kham_DuDieuKien_ChuyenChoTiemVaLuuKetQua()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        var maKham = await _service.KhamAsync(phieu.MaPhieu, Kham(phieu));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.ChoTiem, sau.TrangThai);
        Assert.Equal(TrangThaiChiTiet.DuocChiDinh, Assert.Single(sau.DsChiTietPhieuDangKy).TrangThai);
        var kham = await Db.KhamSangLoc.AsNoTracking().SingleAsync(k => k.MaKham == maKham);
        Assert.Equal(BacSiMau.MaTaiKhoan, kham.MaBacSi);
        Assert.Equal(36.8m, kham.NhietDo);
        Assert.True(kham.CamKetTiem);
    }

    [Fact]
    public async Task Kham_DuDieuKienChuaCamKet_BaoLoi()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        var loi = await Assert.ThrowsAsync<BadRequestException>(() => _service.KhamAsync(phieu.MaPhieu, Kham(phieu, camKet: false)));
        Assert.Contains("camKetTiem", loi.Errors!.Keys);
    }

    [Fact]
    public async Task Kham_ChiDinhTiemNhungKetLuanTamHoan_BaoLoi()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.KhamAsync(phieu.MaPhieu, Kham(phieu, ketLuan: KetLuanKham.TamHoan)));
    }

    [Fact]
    public async Task Kham_SotMaVanChiDinhKhongGhiLyDo_BaoLoi()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.KhamAsync(phieu.MaPhieu, Kham(phieu, nhietDo: 37.8m)));
    }

    [Fact]
    public async Task Kham_SotCoGhiLyDo_ChoPhepVaLuuGhiChu()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);
        var req = Kham(phieu, nhietDo: 37.6m) with { BoQuaCanhBaoSot = true, LyDoBoQuaCanhBaoSot = "Vừa vận động, đo lại 37,2 °C" };

        var maKham = await _service.KhamAsync(phieu.MaPhieu, req);

        Assert.Equal(TrangThaiPhieu.ChoTiem, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai);
        Assert.Contains("Vừa vận động", (await Db.KhamSangLoc.AsNoTracking().SingleAsync(k => k.MaKham == maKham)).KetQuaKham);
    }

    [Fact]
    public async Task Kham_TatCaTamHoan_PhieuTamHoanHoanTienVaBaoNguoiDat()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync(gia: 800_000)], TrangThaiPhieu.ChoKham, daThanhToan: true);
        DangNhap(BacSiMau);

        await _service.KhamAsync(phieu.MaPhieu, Kham(phieu, TrangThaiChiTiet.TamHoan, KetLuanKham.TamHoan, nhietDo: 38.5m));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.TamHoan, sau.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, sau.TrangThaiThanhToan);
        Assert.Equal(800_000, Assert.Single(sau.DsThanhToan).SoTienHoan);
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.MaNguoiNhan == phieu.MaTaiKhoan));
    }

    [Fact]
    public async Task Kham_ThieuQuyetDinhChoMotMui_BaoLoi()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync(), await TaoVaccineAsync()], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);
        var req = Kham(phieu) with { ChiDinh = [new ChiDinhMuiRequest(phieu.DsChiTietPhieuDangKy.First().MaChiTiet, TrangThaiChiTiet.DuocChiDinh)] };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.KhamAsync(phieu.MaPhieu, req));
    }

    [Fact]
    public async Task Kham_RuleEngineKhongChoTiem_BaoLoi()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync(doTuoiTu: 1200)], TrangThaiPhieu.ChoKham);
        DangNhap(BacSiMau);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.KhamAsync(phieu.MaPhieu, Kham(phieu)));
    }

    [Fact]
    public async Task Kham_PhieuChuaCheckIn_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.DaDatLich);
        DangNhap(BacSiMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.KhamAsync(phieu.MaPhieu, Kham(phieu)));
    }

    [Fact]
    public async Task Kham_PhieuCoSoKhac_Bao404()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.ChoKham, maCoSo: LeTanThanhKhe.MaCoSo);
        DangNhap(BacSiMau);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.KhamAsync(phieu.MaPhieu, Kham(phieu)));
    }
}
