using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.LichTiem;

public class LichTiemRuleEngineTests : ServiceTestBase
{
    private readonly LichTiemRuleEngine _engine;

    public LichTiemRuleEngineTests(TestDatabase database) : base(database)
    {
        _engine = new LichTiemRuleEngine(Db);
    }

    private static readonly DateOnly HomNay = GioVietNam.Today;

    [Fact]
    public async Task LichTcmr_TreHaiThangChuaTiem_SoSinhQuaHan_5Trong1DenHan()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-2));

        var lich = await _engine.LichTcmrAsync(hoSo.MaHoSo, HomNay);

        Assert.Equal(TrangThaiMuiDeXuat.QuaHan, lich.Single(m => m.TenVaccine.StartsWith("BCG")).TrangThai);
        Assert.Equal(TrangThaiMuiDeXuat.DenHan, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1).TrangThai);
        Assert.Equal(TrangThaiMuiDeXuat.ChuaDenHan, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 2).TrangThai);
    }

    [Fact]
    public async Task LichTcmr_DaTiemMui1_Mui2DenHanSau30Ngay()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-3));
        var ngayMui1 = HomNay.AddDays(-35);
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Vắc xin 5 trong 1"), ngayMui1);

        var lich = await _engine.LichTcmrAsync(hoSo.MaHoSo, HomNay);

        Assert.Equal(TrangThaiMuiDeXuat.DaTiem, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1).TrangThai);
        var mui2 = lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 2);
        Assert.Equal(TrangThaiMuiDeXuat.DenHan, mui2.TrangThai);
        Assert.True(mui2.NgayDuKien >= ngayMui1.AddDays(30));
    }

    [Fact]
    public async Task LichTcmr_DaTiemHexaximDichVu_TinhLaDaTiem5Trong1()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-3));
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Hexaxim"), HomNay.AddDays(-20));

        var lich = await _engine.LichTcmrAsync(hoSo.MaHoSo, HomNay);

        Assert.Equal(TrangThaiMuiDeXuat.DaTiem, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1).TrangThai);
    }

    [Fact]
    public async Task KiemTra_ChuaDuTuoi_KhongDuocTiem_CoNgaySomNhat()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-1));

        var kq = await _engine.KiemTraAsync(hoSo.MaHoSo, TimVaccine("Hexaxim").MaVaccine, HomNay);

        Assert.False(kq.DuocTiem);
        Assert.Equal(hoSo.NgaySinh.AddMonths(2), kq.NgaySomNhat);
    }

    [Fact]
    public async Task KiemTra_ChuaDuKhoangCachMui_KhongDuocTiem()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-4));
        var hexaxim = TimVaccine("Hexaxim");
        await GhiMuiDaTiemAsync(hoSo, hexaxim, HomNay.AddDays(-10));

        var kq = await _engine.KiemTraAsync(hoSo.MaHoSo, hexaxim.MaVaccine, HomNay);

        Assert.False(kq.DuocTiem);
        Assert.Equal(2, kq.MuiThu);
    }

    [Fact]
    public async Task KiemTra_DuDieuKien_DuocTiemMui1()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));

        var kq = await _engine.KiemTraAsync(hoSo.MaHoSo, TimVaccine("Vaxigrip").MaVaccine, HomNay);

        Assert.True(kq.DuocTiem);
        Assert.Equal(1, kq.MuiThu);
        Assert.Empty(kq.LyDo);
    }

    [Fact]
    public async Task MuiTiepTheoDichVu_TiemDoPhacDo_TraVeMuiKeTiep()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(new DateOnly(1990, 1, 1));
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Engerix-B"), HomNay.AddDays(-40));

        var ds = await _engine.MuiTiepTheoDichVuAsync(hoSo.MaHoSo, HomNay);

        var mui = Assert.Single(ds);
        Assert.Equal(2, mui.MuiThu);
        // Mũi 2 đến hạn sau 30 ngày; đã trễ 10 ngày (chưa quá 30 ngày) nên vẫn là "đến hạn"
        Assert.Equal(TrangThaiMuiDeXuat.DenHan, mui.TrangThai);
    }

    [Fact]
    public async Task TinhNgayHenMuiTiep_HetPhacDo_TraNull()
    {
        var typhim = TimVaccine("Typhim");

        Assert.Null(await _engine.TinhNgayHenMuiTiepAsync(typhim.MaVaccine, 1, HomNay, new DateOnly(1990, 1, 1)));
    }

    [Fact]
    public async Task LichTcmr_Tiem5Trong1VaBopv_KhongTinhNhamMuiSoSinhIpvVaDptNhac()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-2).AddDays(-3));
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Vắc xin 5 trong 1"), HomNay);
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Vắc xin bại liệt uống"), HomNay);

        var lich = await _engine.LichTcmrAsync(hoSo.MaHoSo, HomNay);

        string TrangThai(string ten, int mui = 1) => lich.Single(m => m.TenVaccine.StartsWith(ten) && m.MuiThu == mui).TrangThai;
        Assert.Equal(TrangThaiMuiDeXuat.DaTiem, TrangThai("Vắc xin 5 trong 1"));
        Assert.Equal(TrangThaiMuiDeXuat.DaTiem, TrangThai("Vắc xin bại liệt uống"));
        Assert.Equal(TrangThaiMuiDeXuat.QuaHan, TrangThai("Viêm gan B sơ sinh"));
        Assert.Equal(TrangThaiMuiDeXuat.ChuaDenHan, TrangThai("Vắc xin bại liệt tiêm IPV"));
        Assert.Equal(TrangThaiMuiDeXuat.ChuaDenHan, TrangThai("Vắc xin DPT nhắc lại"));
    }

    [Fact]
    public async Task LichTcmr_HexaximLucHaiThang_KhongThayDuocMuiDptNhacMuoiTamThang()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync(HomNay.AddMonths(-20));
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Hexaxim"), HomNay.AddMonths(-18));

        var lich = await _engine.LichTcmrAsync(hoSo.MaHoSo, HomNay);

        Assert.Equal(TrangThaiMuiDeXuat.DaTiem, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1).TrangThai);
        Assert.NotEqual(TrangThaiMuiDeXuat.DaTiem, lich.Single(m => m.TenVaccine.StartsWith("Vắc xin DPT nhắc lại")).TrangThai);
    }
}
