using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Infrastructure.Data;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

/// <summary>
/// Người dân và nhân viên thao tác ở các request khác nhau nên mỗi lần gọi service dùng một DbContext mới
/// (giống thực tế: DbContext theo request), tránh đọc phải entity cũ đang được theo dõi.
/// </summary>
public class HoTroTuVanServiceTests : ServiceTestBase, IDisposable
{
    private readonly TestDatabase _database;
    private readonly List<AppDbContext> _contexts = [];

    public HoTroTuVanServiceTests(TestDatabase database) : base(database)
    {
        _database = database;
    }

    void IDisposable.Dispose()
    {
        _contexts.ForEach(c => c.Dispose());
        Dispose();
    }

    private AppDbContext MoiRequest()
    {
        var db = _database.CreateContext();
        _contexts.Add(db);
        return db;
    }

    private TroChuyenService NguoiDan()
    {
        var db = MoiRequest();
        var khoTriThuc = new KhoTriThucService(db, new FakeFileStorage(), new BoNhoChiMucTriThuc());
        var troLyAi = new TroLyAiService(db, khoTriThuc, new LichTiemRuleEngine(db), new FakeAiChatProvider());
        return new TroChuyenService(db, CurrentUser, troLyAi, Realtime, new ThongBaoService(db, CurrentUser, Realtime));
    }

    private HoTroTuVanService NhanVien() => new(MoiRequest(), CurrentUser, Realtime);

    private TaiKhoan LeTanThanhKhe => TimTaiKhoan("0900000012");

    /// <summary>Người dân mới chat với AI một câu rồi yêu cầu gặp nhân viên.</summary>
    private async Task<(TaiKhoan NguoiDan, CuocTroChuyenResponse CuocTroChuyen)> TaoYeuCauAsync()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        var c = await NguoiDan().TaoAsync(new TaoCuocTroChuyenRequest(null), null);
        await NguoiDan().GuiTinNhanAsync(c.MaCuocTroChuyen, new GuiTinNhanRequest("Vắc xin cúm tiêm mấy mũi?"), null);
        return (tk, await NguoiDan().GapNhanVienAsync(c.MaCuocTroChuyen, null));
    }

    [Fact]
    public async Task DanhSach_CoYeuCauDangCho_KhongCoCuocChiChatVoiAi()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);
        var chiAi = await NguoiDan().TaoAsync(new TaoCuocTroChuyenRequest(null), null);
        DangNhap(LeTanMau);

        var ds = await NhanVien().LayDanhSachAsync(new CuocTroChuyenQuery { PerPage = 100 });

        Assert.Contains(ds.Data, c => c.MaCuocTroChuyen == yeuCau.MaCuocTroChuyen && c.TrangThai == TrangThaiChat.ChoNhanVien);
        Assert.DoesNotContain(ds.Data, c => c.MaCuocTroChuyen == chiAi.MaCuocTroChuyen);
        await Assert.ThrowsAsync<NotFoundException>(() => NhanVien().LayAsync(chiAi.MaCuocTroChuyen));
    }

    [Fact]
    public async Task ChiTiet_CoCaPhanChatVoiAi()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        DangNhap(LeTanMau);

        var chiTiet = await NhanVien().LayAsync(yeuCau.MaCuocTroChuyen);

        Assert.Contains(chiTiet.TinNhan, t => t.LoaiNguoiGui == LoaiNguoiGui.Ai);
        Assert.Contains(chiTiet.TinNhan, t => t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung);
    }

    [Fact]
    public async Task TiepNhan_GuiTin_Dong_DayRealtimeChoNguoiDan()
    {
        var (nguoiDan, yeuCau) = await TaoYeuCauAsync();
        var ma = yeuCau.MaCuocTroChuyen;
        DangNhap(LeTanMau);

        var daNhan = await NhanVien().TiepNhanAsync(ma);
        Assert.Equal(TrangThaiChat.DangHoTro, daNhan.TrangThai);
        Assert.Equal(LeTanMau.MaTaiKhoan, daNhan.MaNhanVien);

        var tin = await NhanVien().GuiTinNhanAsync(ma, new GuiTinNhanRequest("Chào chị, em hỗ trợ ạ."));
        Assert.Equal(LoaiNguoiGui.NhanVien, tin.LoaiNguoiGui);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.CuocTroChuyen(ma) && g.SuKien == SuKienChat.TinNhanMoi);
        Assert.Contains(Realtime.DaGui, g => g.Nhom == NhomRealtime.TaiKhoan(nguoiDan.MaTaiKhoan) && g.SuKien == SuKienChat.TinNhanMoi);

        var daDong = await NhanVien().DongAsync(ma);
        Assert.Equal(TrangThaiChat.DaDong, daDong.TrangThai);

        DangNhap(nguoiDan);
        var chiTiet = await NguoiDan().LayAsync(ma, null);
        Assert.Contains(chiTiet.TinNhan, t => t.LoaiNguoiGui == LoaiNguoiGui.NhanVien && t.TenNguoiGui == LeTanMau.HoTen);
        await Assert.ThrowsAsync<ConflictException>(() => NguoiDan().GuiTinNhanAsync(ma, new GuiTinNhanRequest("Còn đó không?"), null));
    }

    [Fact]
    public async Task TiepNhan_DaCoNguoiNhan_BaoXungDot()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        DangNhap(LeTanMau);
        await NhanVien().TiepNhanAsync(yeuCau.MaCuocTroChuyen);
        DangNhap(LeTanThanhKhe);

        await Assert.ThrowsAsync<ConflictException>(() => NhanVien().TiepNhanAsync(yeuCau.MaCuocTroChuyen));
    }

    [Fact]
    public async Task NhanVienKhongPhuTrach_KhongGuiDuoc_KhongDongDuoc()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        DangNhap(LeTanMau);
        await NhanVien().TiepNhanAsync(yeuCau.MaCuocTroChuyen);
        DangNhap(LeTanThanhKhe);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => NhanVien().GuiTinNhanAsync(yeuCau.MaCuocTroChuyen, new GuiTinNhanRequest("Xin chào")));
        await Assert.ThrowsAsync<ForbiddenException>(() => NhanVien().DongAsync(yeuCau.MaCuocTroChuyen));

        DangNhap(QuanTriMau); // quản trị viên được đóng hộ
        Assert.Equal(TrangThaiChat.DaDong, (await NhanVien().DongAsync(yeuCau.MaCuocTroChuyen)).TrangThai);
    }

    [Fact]
    public async Task GuiTin_ChuaTiepNhan_BaoXungDot()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        DangNhap(LeTanMau);

        await Assert.ThrowsAsync<ConflictException>(
            () => NhanVien().GuiTinNhanAsync(yeuCau.MaCuocTroChuyen, new GuiTinNhanRequest("Xin chào")));
    }

    [Fact]
    public async Task NguoiDanNhanTin_NhanVienThayChuaDoc_DanhDauDaDoc()
    {
        var (_, yeuCau) = await TaoYeuCauAsync();
        await NguoiDan().GuiTinNhanAsync(yeuCau.MaCuocTroChuyen, new GuiTinNhanRequest("Em cần tư vấn thêm"), null);
        DangNhap(LeTanMau);
        var ds = await NhanVien().LayDanhSachAsync(new CuocTroChuyenQuery { PerPage = 100 });
        Assert.True(ds.Data.Single(c => c.MaCuocTroChuyen == yeuCau.MaCuocTroChuyen).SoTinChuaDoc >= 2);

        await NhanVien().DanhDauDaDocAsync(yeuCau.MaCuocTroChuyen);

        ds = await NhanVien().LayDanhSachAsync(new CuocTroChuyenQuery { PerPage = 100 });
        Assert.Equal(0, ds.Data.Single(c => c.MaCuocTroChuyen == yeuCau.MaCuocTroChuyen).SoTinChuaDoc);
    }
}
