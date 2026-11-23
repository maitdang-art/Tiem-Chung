using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

public class TroChuyenServiceTests : ServiceTestBase
{
    private readonly FakeAiChatProvider _ai = new();
    private readonly TroChuyenService _service;

    public TroChuyenServiceTests(TestDatabase database) : base(database)
    {
        var khoTriThuc = new KhoTriThucService(Db, new FakeFileStorage(), new BoNhoChiMucTriThuc());
        var troLyAi = new TroLyAiService(Db, khoTriThuc, new LichTiemRuleEngine(Db), _ai);
        _service = new TroChuyenService(Db, CurrentUser, troLyAi, Realtime, new ThongBaoService(Db, CurrentUser, Realtime));
    }

    private static string PhienMoi() => Guid.NewGuid().ToString("N");

    private static GuiTinNhanRequest Tin(string noiDung) => new(noiDung);

    [Fact]
    public async Task Khach_GuiTinNhan_LuuTinVaTraLoiCuaAi()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);

        var kq = await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Vắc xin 6 trong 1 giá bao nhiêu?"), phien);

        Assert.Equal(LoaiNguoiGui.NguoiDung, kq.TinNhan.LoaiNguoiGui);
        Assert.Equal(FakeAiChatProvider.TraLoiMau, kq.TraLoi?.NoiDung);
        Assert.Equal(LoaiNguoiGui.Ai, kq.TraLoi?.LoaiNguoiGui);
        var chiTiet = await _service.LayAsync(c.MaCuocTroChuyen, phien);
        Assert.Equal(2, chiTiet.TinNhan.Count);
    }

    [Fact]
    public async Task Khach_KhacPhien_KhongTruyCapDuocCuocTroChuyen()
    {
        var phienA = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phienA);
        var phienB = PhienMoi();

        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayAsync(c.MaCuocTroChuyen, phienB));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("chào"), phienB));
        Assert.Empty(await _service.LayCuaToiAsync(phienB));
        Assert.Single(await _service.LayCuaToiAsync(phienA));
    }

    [Fact]
    public async Task Khach_ThieuMaPhien_BaoLoi()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(new TaoCuocTroChuyenRequest(null), null));
        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(new TaoCuocTroChuyenRequest(null), "ngan"));
    }

    [Fact]
    public async Task NguoiDanKhac_KhongXemDuocCuocTroChuyenCuaNguoiKhac()
    {
        var (a, _) = await TaoNguoiDanMoiAsync();
        var (b, _) = await TaoNguoiDanMoiAsync();
        DangNhap(a);
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), null);
        DangNhap(b);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayAsync(c.MaCuocTroChuyen, null));
    }

    [Fact]
    public async Task Khach_DangNhapSau_NhanLaiCuocTroChuyenCuaPhien()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await _service.LayAsync(c.MaCuocTroChuyen, phien);

        Assert.Equal(tk.MaTaiKhoan, (await Db.CuocTroChuyen.AsNoTracking().FirstAsync(x => x.MaCuocTroChuyen == c.MaCuocTroChuyen)).MaTaiKhoan);
        Assert.Single(await _service.LayCuaToiAsync(null));
    }

    [Fact]
    public async Task GanHoSo_PromptChuaLichDoRuleEngineTinh()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-2).AddDays(-3));
        DangNhap(tk);
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(hoSo.MaHoSo), null);

        await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Bé nhà tôi cần tiêm mũi gì?"), null);

        var yeuCau = Assert.Single(_ai.DaNhan);
        Assert.Equal("claude-sonnet-5-5", yeuCau.MoHinh); // cấu hình AI đang dùng trong dữ liệu mẫu
        Assert.Contains("Rule Engine", yeuCau.PromptHeThong);
        Assert.Contains("[ĐẾN HẠN] Vắc xin 5 trong 1", yeuCau.PromptHeThong);
        Assert.Contains("Hồ sơ test", yeuCau.PromptHeThong);
        Assert.Equal(AiTinNhan.NguoiDung, yeuCau.TinNhan[^1].VaiTro);
    }

    [Fact]
    public async Task GanHoSoCuaNguoiKhac_BaoKhongTimThay()
    {
        var (_, hoSoNguoiKhac) = await TaoNguoiDanMoiAsync();
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.TaoAsync(new TaoCuocTroChuyenRequest(hoSoNguoiKhac.MaHoSo), null));
    }

    [Fact]
    public async Task GoGapNhanVien_DaDangNhap_ChuyenNhanVienDayRealtime_AiImLangSauDo()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), null);

        var kq = await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Gặp nhân viên"), null);

        Assert.Null(kq.TraLoi);
        Assert.Equal(CheDoChat.NhanVien, kq.CuocTroChuyen.CheDo);
        Assert.Equal(TrangThaiChat.ChoNhanVien, kq.CuocTroChuyen.TrangThai);
        Assert.NotNull(kq.CuocTroChuyen.ThoiGianChuyenNhanVien);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.NhanVienTuVan && g.SuKien == SuKienChat.YeuCauHoTro);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.TaiKhoan(LeTanMau.MaTaiKhoan)); // thông báo cho lễ tân

        var tiepTheo = await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Tôi muốn hỏi lịch tiêm"), null);

        Assert.Null(tiepTheo.TraLoi);
        Assert.Empty(_ai.DaNhan);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.CuocTroChuyen(c.MaCuocTroChuyen) && g.SuKien == SuKienChat.TinNhanMoi);
    }

    [Fact]
    public async Task Khach_GoGapNhanVien_DuocNhacDangNhap_VanOCheDoAi()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);

        var kq = await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("gặp nhân viên"), phien);

        Assert.Equal(NoiDungAi.CanDangNhapDeGapNhanVien, kq.TraLoi?.NoiDung);
        Assert.Equal(CheDoChat.Ai, kq.CuocTroChuyen.CheDo);
        await Assert.ThrowsAsync<UnauthorizedException>(() => _service.GapNhanVienAsync(c.MaCuocTroChuyen, phien));
    }

    [Fact]
    public async Task GuiQuaNhanh_BaoQuaNhieuYeuCau()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);
        for (var i = 0; i < GioiHanChat.SoTinNhanMoiPhut; i++)
            await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin($"Câu hỏi {i}"), phien);

        await Assert.ThrowsAsync<TooManyRequestsException>(() => _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Thêm"), phien));
    }

    [Fact]
    public async Task HoiThoaiGuiChoAi_XenKeVaBatDauBangNguoiDung()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);
        await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Câu 1"), phien);

        await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Câu 2"), phien);

        var tin = _ai.DaNhan[^1].TinNhan;
        Assert.Equal([AiTinNhan.NguoiDung, AiTinNhan.TroLy, AiTinNhan.NguoiDung], tin.Select(t => t.VaiTro));
        Assert.Equal("Câu 2", tin[^1].NoiDung);
    }

    [Fact]
    public async Task DanhDauDaDoc_TinCuaAiThanhDaDoc()
    {
        var phien = PhienMoi();
        var c = await _service.TaoAsync(new TaoCuocTroChuyenRequest(null), phien);
        await _service.GuiTinNhanAsync(c.MaCuocTroChuyen, Tin("Xin chào"), phien);
        Assert.Equal(1, (await _service.LayCuaToiAsync(phien))[0].SoTinChuaDoc);

        await _service.DanhDauDaDocAsync(c.MaCuocTroChuyen, phien);

        Assert.Equal(0, (await _service.LayCuaToiAsync(phien))[0].SoTinChuaDoc);
    }
}
