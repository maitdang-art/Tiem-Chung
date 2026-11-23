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

public class MoiTiemServiceTests : TcmrTestBase
{
    private readonly MoiTiemService _service;

    public MoiTiemServiceTests(TestDatabase database) : base(database)
    {
        _service = new MoiTiemService(Db, TaoDieuKienService(), TaoThongBaoService(), CurrentUser);
        DangNhap(QuanTriMau);
    }

    /// <summary>Hồ sơ lễ tân tạo tại quầy: chưa có tài khoản, có SĐT người liên hệ.</summary>
    private async Task<HoSoBenhNhan> TaoTreTaiQuayAsync(string? maPhuongXa = PhuongThanhKhe, int thangTuoi = 2)
    {
        var hoSo = new HoSoBenhNhan
        {
            HoTen = $"Bé tại quầy {Guid.NewGuid():N}"[..20], NgaySinh = GioVietNam.Today.AddMonths(-thangTuoi).AddDays(-3),
            GioiTinh = GioiTinh.Nu, QuanHe = QuanHe.Khac, HoTenNguoiLienHe = "Mẹ bé", SdtNguoiLienHe = "0905000111",
            MaPhuongXa = maPhuongXa, NgayTao = DateTime.UtcNow,
        };
        Db.HoSoBenhNhan.Add(hoSo);
        await Db.SaveChangesAsync();
        return hoSo;
    }

    // ---------------- Đối tượng mời ----------------

    [Fact]
    public async Task XemTruoc_TreDenHanCungPhuong_CoTrongDanhSachKemMuiCanTiem()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync();

        var kq = await _service.XemTruocAsync(dot.MaDot);

        var ungVien = Assert.Single(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
        Assert.True(ungVien.SeMoi);
        Assert.Equal(KenhMoiTiem.TaiKhoan, ungVien.Kenh);
        Assert.Contains(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1);
        Assert.Contains(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin bại liệt uống") && m.MuiThu == 1);
        Assert.DoesNotContain(ungVien.Mui, m => m.TenVaccine.StartsWith("Vắc xin Sởi"));
        Assert.Contains(kq.PhamVi, p => p.MaPhuongXa == PhuongThanhKhe);
    }

    [Fact]
    public async Task XemTruoc_TreKhacPhuong_KhongMoiVaoDotCuaTram()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync(maPhuongXa: PhuongHaiChau);

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
    }

    [Fact]
    public async Task XemTruoc_DotToanThanhPho_MoiCaTreKhacPhuong()
    {
        var dot = await TaoDotAsync(phamVi: []);
        var (_, tre) = await TaoTreAsync(maPhuongXa: PhuongHaiChau);

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.Empty(kq.PhamVi);
        Assert.Contains(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
    }

    [Fact]
    public async Task XemTruoc_HoSoChuaKhaiPhuong_KhongMoi_DemRieng()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync(maPhuongXa: null);

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
        Assert.True(kq.SoHoSoChuaKhaiPhuongXa >= 1);
    }

    [Fact]
    public async Task XemTruoc_NguoiLonNgoaiDoTuoi_KhongCoTrongDanhSach()
    {
        var dot = await TaoDotAsync();
        var (_, nguoiLon) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == nguoiLon.MaHoSo);
    }

    [Fact]
    public async Task XemTruoc_DaTiemCacMuiDenHan_KhongCoTrongDanhSach()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync();
        await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin 5 trong 1"), GioVietNam.Today.AddDays(-1));
        await GhiMuiDaTiemAsync(tre, TimVaccine("Vắc xin bại liệt uống"), GioVietNam.Today.AddDays(-1));

        var kq = await _service.XemTruocAsync(dot.MaDot);

        Assert.DoesNotContain(kq.DanhSach, u => u.MaHoSo == tre.MaHoSo);
    }

    [Fact]
    public async Task XemTruoc_DotDaHuy_BaoXungDot()
    {
        var dot = await TaoDotAsync(trangThai: TrangThaiDot.DaHuy);

        await Assert.ThrowsAsync<ConflictException>(() => _service.XemTruocAsync(dot.MaDot));
    }

    // ---------------- Gửi lời mời ----------------

    [Fact]
    public async Task Gui_MotThongBaoChoMoiTaiKhoan_GhiLoiMoi_KhongMoiLaiLanSau()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        Db.HoSoBenhNhan.Add(new HoSoBenhNhan
        {
            MaTaiKhoan = tk.MaTaiKhoan, HoTen = "Bé Hai", NgaySinh = tre.NgaySinh, GioiTinh = GioiTinh.Nam, QuanHe = QuanHe.Con,
            MaPhuongXa = PhuongThanhKhe, NgayTao = DateTime.UtcNow,
        });
        await Db.SaveChangesAsync();

        var lan1 = await _service.GuiAsync(dot.MaDot);
        var lan2 = await _service.GuiAsync(dot.MaDot);

        Assert.True(lan1.SoTaiKhoan > 0);
        Assert.Equal(0, lan2.Tong);
        var thongBao = await Db.ThongBao.AsNoTracking()
            .SingleAsync(t => t.MaNguoiNhan == tk.MaTaiKhoan && t.LoaiThongBao == LoaiThongBao.MoiTiemTcmr && t.MaDot == dot.MaDot);
        Assert.Contains("Bé Hai", thongBao.NoiDung);
        Assert.Contains(tre.HoTen, thongBao.NoiDung);
        var loiMoi = await Db.MoiTiem.AsNoTracking().SingleAsync(m => m.MaDot == dot.MaDot && m.MaHoSo == tre.MaHoSo);
        Assert.Equal(KenhMoiTiem.TaiKhoan, loiMoi.Kenh);
        Assert.Equal(TrangThaiMoiTiem.DaGui, loiMoi.TrangThai);
        Assert.False(loiMoi.TuDong);
        Assert.Equal(QuanTriMau.MaTaiKhoan, loiMoi.MaNguoiThucHien);
        Assert.StartsWith($"MT-{dot.MaDot}-", loiMoi.MaMoiTiem);
        Assert.True((await _service.XemTruocAsync(dot.MaDot)).DanhSach.Where(u => u.MaTaiKhoan == tk.MaTaiKhoan).All(u => u.DaMoi));
    }

    [Fact]
    public async Task Gui_HoSoDaDangKy_KhongMoi()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(dot, tk, tre);
        DangNhap(QuanTriMau);

        await _service.GuiAsync(dot.MaDot);

        Assert.Equal(0, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.MoiTiemTcmr, dot.MaDot));
        Assert.True((await _service.XemTruocAsync(dot.MaDot)).DanhSach.Single(u => u.MaHoSo == tre.MaHoSo).DaDangKy);
    }

    [Fact]
    public async Task Gui_HoSoChuaCoTaiKhoan_VaoDanhSachCanLienHe_GhiKetQua()
    {
        var dot = await TaoDotAsync();
        var tre = await TaoTreTaiQuayAsync();

        var kq = await _service.GuiAsync(dot.MaDot);

        Assert.True(kq.SoHoSoCanLienHe >= 1);
        var lienHe = Assert.Single(await _service.LayCanLienHeAsync(dot.MaDot), m => m.MaHoSo == tre.MaHoSo);
        Assert.Equal(TrangThaiMoiTiem.ChoLienHe, lienHe.TrangThai);
        Assert.Equal("0905000111", lienHe.SdtNguoiLienHe);
        Assert.NotEmpty(lienHe.Mui);

        await _service.CapNhatLienHeAsync(lienHe.MaMoiTiem,
            new CapNhatLienHeMoiTiemRequest(TrangThaiMoiTiem.DaLienHe, "Mẹ hẹn sáng thứ 7 đưa bé đến"));

        var daGhi = Assert.Single(await _service.LayCanLienHeAsync(dot.MaDot), m => m.MaHoSo == tre.MaHoSo);
        Assert.Equal(TrangThaiMoiTiem.DaLienHe, daGhi.TrangThai);
        Assert.Equal("Mẹ hẹn sáng thứ 7 đưa bé đến", daGhi.GhiChu);
        Assert.NotNull(daGhi.NguoiCapNhat);
    }

    [Fact]
    public async Task CapNhatLienHe_LoiMoiQuaTaiKhoan_BaoXungDot()
    {
        var dot = await TaoDotAsync();
        var (_, tre) = await TaoTreAsync();
        await _service.GuiAsync(dot.MaDot);
        var loiMoi = await Db.MoiTiem.AsNoTracking().SingleAsync(m => m.MaDot == dot.MaDot && m.MaHoSo == tre.MaHoSo);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CapNhatLienHeAsync(
            loiMoi.MaMoiTiem, new CapNhatLienHeMoiTiemRequest(TrangThaiMoiTiem.DaLienHe, null)));
    }

    // ---------------- Tự động mời ----------------

    [Fact]
    public async Task TuDongMoi_DotTrongSoNgay_MoiTreMoi_KhongGuiTrung()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today.AddDays(3));
        var (tk, tre) = await TaoTreAsync();

        await _service.TuDongMoiAsync(7);
        await _service.TuDongMoiAsync(7);

        var loiMoi = await Db.MoiTiem.AsNoTracking().SingleAsync(m => m.MaDot == dot.MaDot && m.MaHoSo == tre.MaHoSo);
        Assert.True(loiMoi.TuDong);
        Assert.Null(loiMoi.MaNguoiThucHien);
        Assert.Equal(1, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.MoiTiemTcmr, dot.MaDot));

        // Trẻ mới tạo hồ sơ sau lần chạy trước được mời bổ sung ở lần chạy sau
        var (_, treMoi) = await TaoTreAsync();
        await _service.TuDongMoiAsync(7);
        Assert.True(await Db.MoiTiem.AnyAsync(m => m.MaDot == dot.MaDot && m.MaHoSo == treMoi.MaHoSo));
    }

    [Fact]
    public async Task TuDongMoi_DotConXa_ChuaMoi()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today.AddDays(20));
        await TaoTreAsync();

        await _service.TuDongMoiAsync(7);

        Assert.False(await Db.MoiTiem.AnyAsync(m => m.MaDot == dot.MaDot));
    }

    // ---------------- Phân quyền lễ tân ----------------

    [Fact]
    public async Task LeTanCoSoKhac_KhongXemDuocDanhSachLienHe()
    {
        var dot = await TaoDotAsync();
        DangNhap(LeTanMau); // lễ tân trung tâm Hải Châu, đợt ở trạm Thanh Khê

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.LayCanLienHeAsync(dot.MaDot));
    }

    [Fact]
    public async Task LeTanTram_ChiThayDotCuaCoSoMinh()
    {
        var dot = await TaoDotAsync();
        var leTanTram = TimTaiKhoan("0900000012");
        DangNhap(leTanTram);

        var ds = await _service.LayDotAsync();

        Assert.Contains(ds, d => d.MaDot == dot.MaDot);
        Assert.All(ds, d => Assert.Equal(leTanTram.MaCoSo, d.MaCoSo));
    }
}
