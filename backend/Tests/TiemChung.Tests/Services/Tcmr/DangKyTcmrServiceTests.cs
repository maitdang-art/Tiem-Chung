using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.Tcmr;

public class DangKyTcmrServiceTests : TcmrTestBase
{
    private readonly DangKyTcmrService _service;

    public DangKyTcmrServiceTests(TestDatabase database) : base(database)
    {
        _service = TaoDangKyService();
    }

    /// <summary>Gọi đăng ký bằng người dùng đang đăng nhập với các vắc xin chọn theo tên.</summary>
    private async Task<string> GuiDangKyAsync(DotTiemChung dot, HoSoBenhNhan hoSo, params string[] vaccine) =>
        (await _service.DangKyAsync(dot.MaDot, new DangKyDotRequest(hoSo.MaHoSo, vaccine.Select(v => TimVaccine(v).MaVaccine).ToList())))
        .MaPhieu;

    [Fact]
    public async Task LayDotDangMo_CoDotMau_ConLaiBangSoLuongToiDa()
    {
        var ds = await _service.LayDotDangMoAsync();

        var mau = Assert.Single(ds, d => d.TenDot.Contains("Trạm Y tế phường Thanh Khê"));
        Assert.Equal(80, mau.ConLai);
        Assert.Equal(7, mau.Vaccine.Count);
    }

    [Fact]
    public async Task LayDotDangMo_KhongCoDotDaHuy()
    {
        var dot = await TaoDotAsync(trangThai: TrangThaiDot.DaHuy);

        Assert.DoesNotContain(await _service.LayDotDangMoAsync(), d => d.MaDot == dot.MaDot);
    }

    [Fact]
    public async Task LayHoSoTrongDot_BeAnCoMuiDenHan_MeNgoaiDoTuoi()
    {
        DangNhapNguoiDan();
        var dotMau = await Db.DotTiemChung.AsNoTracking().FirstAsync(d => d.TenDot.Contains("Trạm Y tế phường Thanh Khê"));

        var ds = await _service.LayHoSoTrongDotAsync(dotMau.MaDot);

        var an = ds.Single(h => h.HoTen == "Trần Gia An");
        Assert.Contains(an.MuiCoTheTiem, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1);
        Assert.Contains(an.MuiCoTheTiem, m => m.TenVaccine.StartsWith("Vắc xin bại liệt uống") && m.MuiThu == 1);
        Assert.Null(an.LyDoKhongDuDieuKien);
        Assert.StartsWith("Ngoài độ tuổi", ds.Single(h => h.HoTen == "Nguyễn Thị Lan").LyDoKhongDuDieuKien);
    }

    [Fact]
    public async Task DangKy_HopLe_TaoPhieuTcmrMienPhiDaDuyet()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);

        var ma = await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1", "Vắc xin bại liệt uống");

        var phieu = await Db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy).AsNoTracking().FirstAsync(p => p.MaPhieu == ma);
        Assert.Equal(dot.MaDot, phieu.MaDot);
        Assert.Null(phieu.MaKhungGio);
        Assert.Equal(dot.MaCoSo, phieu.MaCoSo);
        Assert.Equal(0, phieu.TongTien);
        Assert.Equal(TrangThaiPhieu.DaDatLich, phieu.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.MienPhi, phieu.TrangThaiThanhToan);
        Assert.StartsWith("PDK-MR-", phieu.MaPhieu);
        Assert.Equal(phieu.MaPhieu, phieu.SoDon);
        Assert.Equal(2, phieu.DsChiTietPhieuDangKy.Count);
        Assert.All(phieu.DsChiTietPhieuDangKy, c =>
        {
            Assert.Equal(0, c.DonGia);
            Assert.Equal(1, c.MuiThu);
            Assert.Equal(TrangThaiChiTiet.ChoTiem, c.TrangThai);
        });
    }

    [Fact]
    public async Task DangKy_SauKhiDangKy_HoSoHienPhieuVaGiamChoConLai()
    {
        var dot = await TaoDotAsync(soLuongToiDa: 5);
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);

        await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1");

        var hoSo = Assert.Single(await _service.LayHoSoTrongDotAsync(dot.MaDot));
        Assert.NotNull(hoSo.PhieuDaDangKy);
        Assert.True(hoSo.PhieuDaDangKy.DuocHuy);
        Assert.Equal(4, (await _service.LayDotDangMoAsync()).Single(d => d.MaDot == dot.MaDot).ConLai);
    }

    [Fact]
    public async Task DangKy_HetCho_BaoXungDot()
    {
        var dot = await TaoDotAsync(soLuongToiDa: 1);
        var (a, treA) = await TaoTreAsync();
        var (b, treB) = await TaoTreAsync();
        DangNhap(a);
        await GuiDangKyAsync(dot, treA, "Vắc xin 5 trong 1");
        DangNhap(b);

        var loi = await Assert.ThrowsAsync<ConflictException>(() => GuiDangKyAsync(dot, treB, "Vắc xin 5 trong 1"));
        Assert.Contains("đủ số lượng", loi.Message);
    }

    [Fact]
    public async Task DangKy_HetLieuDuocCap_BaoXungDot()
    {
        var dot = await TaoDotAsync(soLuongCap: 1);
        var (a, treA) = await TaoTreAsync();
        var (b, treB) = await TaoTreAsync();
        DangNhap(a);
        await GuiDangKyAsync(dot, treA, "Vắc xin 5 trong 1");
        DangNhap(b);

        var loi = await Assert.ThrowsAsync<ConflictException>(() => GuiDangKyAsync(dot, treB, "Vắc xin 5 trong 1"));
        Assert.Contains("hết số liều", loi.Message);
    }

    [Fact]
    public async Task DangKy_NgoaiDoTuoi_BaoLoi()
    {
        var dot = await TaoDotAsync();
        var (tk, nguoiLon) = await TaoNguoiDanMoiAsync(new DateOnly(1995, 1, 1));
        DangNhap(tk);

        await Assert.ThrowsAsync<BadRequestException>(() => GuiDangKyAsync(dot, nguoiLon, "Vắc xin 5 trong 1"));
    }

    [Fact]
    public async Task DangKy_DaDangKyDot_BaoXungDot()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);
        await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1");

        var loi = await Assert.ThrowsAsync<ConflictException>(() => GuiDangKyAsync(dot, tre, "Vắc xin bại liệt uống"));
        Assert.Contains("đã đăng ký", loi.Message);
    }

    [Fact]
    public async Task DangKy_VaccineChuaDenHan_BaoLoi()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);

        var loi = await Assert.ThrowsAsync<BadRequestException>(() => GuiDangKyAsync(dot, tre, "Vắc xin Sởi – Rubella"));
        Assert.Contains("chưa đến hạn", loi.Message);
    }

    [Fact]
    public async Task DangKy_DaTiemMuiDenHan_BaoLoi()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin 5 trong 1"), GioVietNam.Today.AddDays(-1));
        DangNhap(tk);

        await Assert.ThrowsAsync<BadRequestException>(() => GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1"));
    }

    [Fact]
    public async Task DangKy_HoSoNguoiKhac_Bao404()
    {
        var dot = await TaoDotAsync();
        var (_, treNguoiKhac) = await TaoTreAsync();
        var (tk, _) = await TaoTreAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() => GuiDangKyAsync(dot, treNguoiKhac, "Vắc xin 5 trong 1"));
    }

    [Fact]
    public async Task DangKy_DotTamDung_BaoXungDot()
    {
        var dot = await TaoDotAsync(trangThai: TrangThaiDot.TamDung);
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1"));
    }

    [Fact]
    public async Task Huy_TruocNgayDot_PhieuDaHuyVaTraCho()
    {
        var dot = await TaoDotAsync(soLuongToiDa: 1);
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);
        var ma = await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1");

        await _service.HuyAsync(ma, new HuyDangKyRequest(null));

        var phieu = await Db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy).AsNoTracking().FirstAsync(p => p.MaPhieu == ma);
        Assert.Equal(TrangThaiPhieu.DaHuy, phieu.TrangThai);
        Assert.All(phieu.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        // Hủy xong thì đăng ký lại được (chỗ đã được trả)
        await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1");
    }

    [Fact]
    public async Task Huy_DaDenNgayDot_BaoXungDot()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today, trangThai: TrangThaiDot.DangDienRa);
        var (tk, tre) = await TaoTreAsync();
        DangNhap(tk);
        var ma = await GuiDangKyAsync(dot, tre, "Vắc xin 5 trong 1");

        await Assert.ThrowsAsync<ConflictException>(() => _service.HuyAsync(ma, new HuyDangKyRequest(null)));
    }

    [Fact]
    public async Task Huy_PhieuNguoiKhac_Bao404()
    {
        var dot = await TaoDotAsync();
        var (a, treA) = await TaoTreAsync();
        DangNhap(a);
        var ma = await GuiDangKyAsync(dot, treA, "Vắc xin 5 trong 1");
        var (b, _) = await TaoTreAsync();
        DangNhap(b);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.HuyAsync(ma, new HuyDangKyRequest(null)));
    }
}
