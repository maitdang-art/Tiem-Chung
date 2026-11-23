using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TaiCoSo;

public class TiemChungServiceTests : TaiCoSoTestBase
{
    private readonly TiemChungService _service;

    private static readonly TiemMuiRequest TiemBapTay = new(null, "BAP_TAY_TRAI");
    private static readonly KetThucTheoDoiRequest BinhThuong = new(false, null, null, null, KetLuanTheoDoi.BinhThuong);

    public TiemChungServiceTests(TestDatabase database) : base(database)
    {
        _service = new TiemChungService(Db, CurrentUser, new LichTiemRuleEngine(Db), TaoThongBaoService());
    }

    private Task<int> TonKhoAsync(string maLo) =>
        Db.LoVaccine.AsNoTracking().Where(l => l.MaLo == maLo).Select(l => l.SoLuongTon).FirstAsync();

    [Fact]
    public async Task Tiem_KhongChonLo_DungLoHetHanSomNhatVaTruTon()
    {
        var v = await TaoVaccineAsync();
        var loXa = await TaoLoAsync(v, GioVietNam.Today.AddMonths(12));
        var loGan = await TaoLoAsync(v, GioVietNam.Today.AddMonths(2));
        await TaoLoAsync(v, GioVietNam.Today.AddDays(-1)); // đã hết hạn
        await TaoLoAsync(v, GioVietNam.Today.AddDays(5), soLuongTon: 0); // hết hàng
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongMau);

        var chiTiet = await _service.LayAsync(phieu.MaPhieu);
        var maTheoDoi = await _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay);

        Assert.Equal(loGan.MaLo, Assert.Single(chiTiet.Lo).LoKhaDung[0].MaLo);
        Assert.Equal(2, chiTiet.Lo[0].LoKhaDung.Count);
        Assert.Equal(9, await TonKhoAsync(loGan.MaLo));
        Assert.Equal(10, await TonKhoAsync(loXa.MaLo));
        var theoDoi = await Db.TheoDoiSauTiem.AsNoTracking().Include(t => t.LichSu).SingleAsync(t => t.MaTheoDoi == maTheoDoi);
        Assert.Equal(loGan.MaLo, theoDoi.LichSu.MaLo);
        Assert.Equal(KetLuanTheoDoi.DangTheoDoi, theoDoi.KetLuan);
        Assert.Null(theoDoi.ThoiGianKetThuc);
    }

    [Fact]
    public async Task Tiem_GhiLichSuTiemVaNgayHenMuiTiep()
    {
        var v = await TaoVaccineAsync();
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(6));
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        var maChiTiet = phieu.DsChiTietPhieuDangKy.Single().MaChiTiet;
        DangNhap(DieuDuongMau);

        await _service.TiemAsync(maChiTiet, TiemBapTay);

        var lichSu = await Db.LichSuTiem.AsNoTracking().SingleAsync(l => l.MaChiTiet == maChiTiet);
        Assert.Equal(phieu.MaHoSo, lichSu.MaHoSo);
        Assert.Equal(DieuDuongMau.MaTaiKhoan, lichSu.MaDieuDuong);
        Assert.Equal(CoSoHaiChau, lichSu.MaCoSo);
        Assert.Equal(1, lichSu.MuiThu);
        Assert.Equal("BAP_TAY_TRAI", lichSu.ViTriTiem);
        Assert.Equal(TrangThaiLichSu.DaTiem, lichSu.TrangThai);
        Assert.Equal(GioVietNam.Today.AddDays(30), lichSu.NgayHenMuiTiep); // phác đồ mũi 2 cách 30 ngày
        Assert.Equal(TrangThaiChiTiet.DaTiem, (await DocPhieuAsync(phieu.MaPhieu)).DsChiTietPhieuDangKy.Single().TrangThai);
    }

    [Fact]
    public async Task Tiem_PhieuDichVuChuaThanhToan_BaoXungDot()
    {
        var v = await TaoVaccineAsync();
        var lo = await TaoLoAsync(v, GioVietNam.Today.AddMonths(6));
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh);
        DangNhap(DieuDuongMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay));
        Assert.Equal(10, await TonKhoAsync(lo.MaLo));
        Assert.False((await _service.LayAsync(phieu.MaPhieu)).DuocTiem);
    }

    [Fact]
    public async Task Tiem_ChonLoDaHetHang_BaoXungDot()
    {
        var v = await TaoVaccineAsync();
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(6));
        var loHet = await TaoLoAsync(v, GioVietNam.Today.AddMonths(3), soLuongTon: 0);
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongMau);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay with { MaLo = loHet.MaLo }));
    }

    [Fact]
    public async Task Tiem_CoSoHetVaccine_BaoXungDot()
    {
        var v = await TaoVaccineAsync();
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(6), maCoSo: LeTanThanhKhe.MaCoSo); // lô ở cơ sở khác
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongMau);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay));
    }

    [Fact]
    public async Task Tiem_PhieuTcmr_ChiDungLoNhaNuocCap()
    {
        var v = await TaoVaccineAsync(tcmr: true);
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(1)); // lô mua, hạn gần hơn nhưng không được dùng cho TCMR
        var loCap = await TaoLoAsync(v, GioVietNam.Today.AddMonths(6), nguonCap: NguonCap.NhaNuocCap);
        var phieu = await TaoPhieuTcmrAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh);
        var maChiTiet = phieu.DsChiTietPhieuDangKy.Single().MaChiTiet;
        DangNhap(DieuDuongMau);

        await _service.TiemAsync(maChiTiet, TiemBapTay);

        Assert.Equal(loCap.MaLo, (await Db.LichSuTiem.AsNoTracking().SingleAsync(l => l.MaChiTiet == maChiTiet)).MaLo);
    }

    [Fact]
    public async Task Tiem_MuiCoSoKhac_Bao404()
    {
        var v = await TaoVaccineAsync();
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongThanhKhe);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay));
    }

    [Fact]
    public async Task KetThucTheoDoi_ChuaDu30Phut_BaoXungDot()
    {
        var (_, maTheoDoi) = await TiemMotMuiAsync();

        await Assert.ThrowsAsync<ConflictException>(() => _service.KetThucTheoDoiAsync(maTheoDoi, BinhThuong));
    }

    [Fact]
    public async Task KetThucTheoDoi_PhanUngNang_DuocKetThucSom()
    {
        var (phieu, maTheoDoi) = await TiemMotMuiAsync();
        var req = new KetThucTheoDoiRequest(true, MucDoPhanUng.Nang, "Khó thở, nổi mề đay", "Tiêm adrenalin, chuyển viện", KetLuanTheoDoi.ChuyenVien);

        await _service.KetThucTheoDoiAsync(maTheoDoi, req);

        var theoDoi = await Db.TheoDoiSauTiem.AsNoTracking().SingleAsync(t => t.MaTheoDoi == maTheoDoi);
        Assert.NotNull(theoDoi.ThoiGianKetThuc);
        Assert.Equal(MucDoPhanUng.Nang, theoDoi.MucDo);
        Assert.Equal(TrangThaiPhieu.HoanThanh, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai);
    }

    [Fact]
    public async Task KetThucTheoDoi_PhanUngNangThieuXuTri_BaoLoi()
    {
        var (_, maTheoDoi) = await TiemMotMuiAsync();
        var req = new KetThucTheoDoiRequest(true, MucDoPhanUng.Nang, "Khó thở", null, KetLuanTheoDoi.ChuyenVien);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.KetThucTheoDoiAsync(maTheoDoi, req));
    }

    [Fact]
    public async Task KetThucTheoDoi_Du30Phut_HoanTatHoanThanhPhieuVaGuiDanDo()
    {
        var (phieu, maTheoDoi) = await TiemMotMuiAsync();
        await LuiGioTheoDoiAsync(maTheoDoi, 31);

        await _service.KetThucTheoDoiAsync(maTheoDoi, BinhThuong);

        var lichSu = await Db.TheoDoiSauTiem.AsNoTracking().Where(t => t.MaTheoDoi == maTheoDoi).Select(t => t.LichSu).SingleAsync();
        Assert.Equal(TrangThaiLichSu.HoanTat, lichSu.TrangThai);
        Assert.Equal(TrangThaiPhieu.HoanThanh, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai);
        var danDo = await Db.ThongBao.AsNoTracking()
            .SingleAsync(t => t.MaPhieu == phieu.MaPhieu && t.LoaiThongBao == LoaiThongBao.DanDoSauTiem);
        Assert.Equal(phieu.MaTaiKhoan, danDo.MaNguoiNhan);
        Assert.Contains("24 giờ", danDo.NoiDung);
        Assert.Contains(GioVietNam.Today.AddDays(30).ToString("dd/MM/yyyy"), danDo.NoiDung);
    }

    [Fact]
    public async Task HoanThanh_CoMuiKhongTiem_HoanTienPhanChuaTiem()
    {
        var tiem = await TaoVaccineAsync(gia: 600_000);
        var khongTiem = await TaoVaccineAsync(gia: 400_000);
        await TaoLoAsync(tiem, GioVietNam.Today.AddMonths(6));
        var phieu = await TaoPhieuDichVuAsync([tiem, khongTiem], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongMau);

        var maTheoDoi = await _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single(c => c.MaVaccine == tiem.MaVaccine).MaChiTiet, TiemBapTay);
        await _service.HuyMuiAsync(phieu.DsChiTietPhieuDangKy.Single(c => c.MaVaccine == khongTiem.MaVaccine).MaChiTiet);
        Assert.Equal(TrangThaiPhieu.ChoTiem, (await DocPhieuAsync(phieu.MaPhieu)).TrangThai); // còn đang theo dõi
        await LuiGioTheoDoiAsync(maTheoDoi, 45);
        await _service.KetThucTheoDoiAsync(maTheoDoi, BinhThuong);

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.HoanThanh, sau.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, sau.TrangThaiThanhToan);
        var tt = Assert.Single(sau.DsThanhToan);
        Assert.Equal(400_000, tt.SoTienHoan);
        Assert.Equal(TrangThaiThanhToan.ThanhCong, tt.TrangThai);
    }

    [Fact]
    public async Task DangTheoDoi_ChiNguoiTiemTaiCoSoMinh()
    {
        var (_, maTheoDoi) = await TiemMotMuiAsync();

        var cuaToi = await _service.DangTheoDoiAsync();
        DangNhap(DieuDuongThanhKhe);
        var coSoKhac = await _service.DangTheoDoiAsync();

        var dong = Assert.Single(cuaToi, t => t.MaTheoDoi == maTheoDoi);
        Assert.Equal(dong.ThoiGianBatDau.AddMinutes(QuyTrinhTaiCoSo.SoPhutTheoDoiToiThieu), dong.ThoiGianDuKienKetThuc);
        Assert.DoesNotContain(coSoKhac, t => t.MaTheoDoi == maTheoDoi);
    }

    [Fact]
    public async Task HangCho_ChiPhieuConMuiChoTiem()
    {
        var v = await TaoVaccineAsync();
        var choTiem = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        var choKham = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoKham);
        DangNhap(DieuDuongMau);

        var ds = await _service.HangChoAsync(null);

        Assert.Contains(ds, p => p.MaPhieu == choTiem.MaPhieu);
        Assert.DoesNotContain(ds, p => p.MaPhieu == choKham.MaPhieu);
    }

    /// <summary>Phiếu dịch vụ 1 mũi đã thanh toán, điều dưỡng Hải Châu vừa tiêm xong.</summary>
    private async Task<(Domain.Entities.PhieuDangKy Phieu, string MaTheoDoi)> TiemMotMuiAsync()
    {
        var v = await TaoVaccineAsync();
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(6));
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        DangNhap(DieuDuongMau);
        return (phieu, await _service.TiemAsync(phieu.DsChiTietPhieuDangKy.Single().MaChiTiet, TiemBapTay));
    }

    [Fact]
    public async Task Tiem_VaccineUongChonViTriTiem_BaoLoi_ChonUong_ThanhCong()
    {
        var v = await TaoVaccineAsync(duongDung: DuongDung.Uong);
        await TaoLoAsync(v, GioVietNam.Today.AddMonths(6));
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoTiem, TrangThaiChiTiet.DuocChiDinh, daThanhToan: true);
        var maChiTiet = phieu.DsChiTietPhieuDangKy.Single().MaChiTiet;
        DangNhap(DieuDuongMau);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TiemAsync(maChiTiet, TiemBapTay));
        var maTheoDoi = await _service.TiemAsync(maChiTiet, TiemBapTay with { ViTriTiem = ViTriTiem.Uong });

        Assert.False(string.IsNullOrEmpty(maTheoDoi));
    }
}
