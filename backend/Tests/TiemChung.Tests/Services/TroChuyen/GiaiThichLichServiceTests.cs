using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.GiaiThichLich;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

public class GiaiThichLichServiceTests : ServiceTestBase
{
    private readonly FakeAiChatProvider _ai = new();
    private readonly LichTiemRuleEngine _ruleEngine;
    private readonly GiaiThichLichService _service;

    public GiaiThichLichServiceTests(TestDatabase database) : base(database)
    {
        _ruleEngine = new LichTiemRuleEngine(Db);
        var khoTriThuc = new KhoTriThucService(Db, new FakeFileStorage(), new BoNhoChiMucTriThuc());
        var troLyAi = new TroLyAiService(Db, khoTriThuc, _ruleEngine, _ai);
        _service = new GiaiThichLichService(Db, CurrentUser, new HoSoService(Db, CurrentUser, _ruleEngine), _ruleEngine, troLyAi);
    }

    [Fact]
    public async Task Tao_LuuMoiMuiGoiYMotDong_NgayLayTuRuleEngine()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-2).AddDays(-3));
        DangNhap(tk);

        var kq = await _service.TaoAsync(hoSo.MaHoSo, new TaoGiaiThichLichRequest(null));

        Assert.Equal(FakeAiChatProvider.TraLoiMau, kq.GiaiThich);
        var muiNamTrongMot = Assert.Single(kq.DanhSach, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1"));
        Assert.Equal(1, muiNamTrongMot.MuiThu);
        Assert.Equal(TrangThaiMuiDeXuat.DenHan, muiNamTrongMot.TrangThai);

        var tcmr = await _ruleEngine.LichTcmrAsync(hoSo.MaHoSo);
        var lichRuleEngine = tcmr.Single(m => m.MaVaccine == muiNamTrongMot.MaVaccine && m.MuiThu == 1);
        Assert.Equal(lichRuleEngine.NgayDuKien, muiNamTrongMot.NgayGoiY);

        var dong = await Db.KetQuaGoiYLich.AsNoTracking().Where(k => k.MaHoSo == hoSo.MaHoSo).ToListAsync();
        Assert.Equal(kq.DanhSach.Count, dong.Count);
        Assert.All(dong, d => Assert.Equal(FakeAiChatProvider.TraLoiMau, d.GiaiThichAi));

        // AI chỉ được giao giải thích dữ liệu Rule Engine
        var prompt = Assert.Single(_ai.DaNhan).PromptHeThong;
        Assert.Contains($"tiêm được từ ngày {lichRuleEngine.NgayDuKien:dd/MM/yyyy}", prompt);
        Assert.Contains("Tuyệt đối không tự suy ra", prompt);
    }

    [Fact]
    public async Task LichSu_NhomTheoLanGiaiThich()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-2).AddDays(-3));
        DangNhap(tk);
        var kq = await _service.TaoAsync(hoSo.MaHoSo, new TaoGiaiThichLichRequest(null));

        var lichSu = await _service.LayLichSuAsync(hoSo.MaHoSo);

        var lan = Assert.Single(lichSu);
        Assert.Equal(kq.DanhSach.Count, lan.DanhSach.Count);
        Assert.Equal(FakeAiChatProvider.TraLoiMau, lan.GiaiThich);
    }

    [Fact]
    public async Task Tao_BamLienTuc_BaoQuaNhieuYeuCau()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-2).AddDays(-3));
        DangNhap(tk);
        await _service.TaoAsync(hoSo.MaHoSo, new TaoGiaiThichLichRequest(null));

        await Assert.ThrowsAsync<TooManyRequestsException>(() => _service.TaoAsync(hoSo.MaHoSo, new TaoGiaiThichLichRequest(null)));
    }

    [Fact]
    public async Task Tao_HoSoNguoiKhac_BaoKhongTimThay()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var (khac, _) = await TaoNguoiDanMoiAsync();
        DangNhap(khac);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.TaoAsync(hoSo.MaHoSo, new TaoGiaiThichLichRequest(null)));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayLichSuAsync(hoSo.MaHoSo));
    }

    [Fact]
    public void ChonMuiGoiY_MoiVaccineMotMuiChuaTiemSomNhat()
    {
        var v = "KHONG-TON-TAI";
        var homNay = GioVietNam.Today;
        List<MuiTiemDeXuatResponse> lich =
        [
            new(v, "A", true, 1, 2, homNay.AddDays(-60), TrangThaiMuiDeXuat.DaTiem, null),
            new(v, "A", true, 2, 3, homNay, TrangThaiMuiDeXuat.DenHan, null),
            new(v, "A", true, 3, 4, homNay.AddDays(30), TrangThaiMuiDeXuat.ChuaDenHan, null),
        ];

        var goiY = Assert.Single(NguCanhLichTiem.ChonMuiGoiY(lich));

        Assert.Equal(2, goiY.MuiThu);
    }
}
