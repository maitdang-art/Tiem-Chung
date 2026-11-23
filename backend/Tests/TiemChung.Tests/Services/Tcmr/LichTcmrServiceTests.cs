using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.Tcmr;

public class LichTcmrServiceTests : ServiceTestBase
{
    private readonly LichTcmrService _service;

    public LichTcmrServiceTests(TestDatabase database) : base(database)
    {
        _service = new LichTcmrService(Db);
    }

    [Fact]
    public async Task LayDanhSach_SapTheoThangTuoi()
    {
        var ds = await _service.LayDanhSachAsync();

        Assert.NotEmpty(ds);
        Assert.Equal(ds.OrderBy(l => l.DoTuoiThang).Select(l => l.DoTuoiThang), ds.Select(l => l.DoTuoiThang));
    }

    [Fact]
    public async Task Tao_CapNhat_Xoa_MuiTrongLich()
    {
        var bcg = TimVaccine("BCG");

        var ma = await _service.TaoAsync(new LuuLichTcmrRequest(bcg.MaVaccine, 2, 1, false, "Mũi thử nghiệm"));
        await _service.CapNhatAsync(ma, new LuuLichTcmrRequest(bcg.MaVaccine, 2, 3, true, "  "));
        var mui = (await _service.LayDanhSachAsync()).Single(l => l.MaLichCt == ma);
        Assert.Equal(3, mui.DoTuoiThang);
        Assert.Null(mui.GhiChu);

        await _service.XoaAsync(ma);
        Assert.False(await Db.LichTiemChuongTrinh.AnyAsync(l => l.MaLichCt == ma));
    }

    [Fact]
    public async Task Tao_VaccineDichVu_BaoLoi()
    {
        var req = new LuuLichTcmrRequest(TimVaccine("Hexaxim").MaVaccine, 1, 2, true, null);

        var loi = await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
        Assert.Contains("maVaccine", loi.Errors!.Keys);
    }

    [Fact]
    public async Task Tao_TrungMuiDaCo_BaoXungDot()
    {
        var req = new LuuLichTcmrRequest(TimVaccine("Vắc xin 5 trong 1").MaVaccine, 1, 2, true, null);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Tao_MuiNgoaiKhoangTuoiCuaVaccine_CanhBao_XacNhanThiLuu()
    {
        // MVVAC (sởi) dùng từ 9 tháng tuổi – đặt mũi lúc 6 tháng (ví dụ chống dịch) phải được xác nhận
        var soi = TimVaccine("Vắc xin Sởi (MVVAC)");
        var req = new LuuLichTcmrRequest(soi.MaVaccine, 5, 6, false, "Tiêm sớm khi có dịch");

        var loi = await Assert.ThrowsAsync<CanhBaoException>(() => _service.TaoAsync(req));
        Assert.Contains("9 tháng tuổi", Assert.Single(loi.Errors![CanhBaoException.Khoa]));

        var ma = await _service.TaoAsync(req with { BoQuaCanhBao = true });
        Assert.False(string.IsNullOrEmpty(ma));
    }
}
