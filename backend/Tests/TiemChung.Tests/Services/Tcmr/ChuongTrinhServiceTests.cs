using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.Tcmr;

public class ChuongTrinhServiceTests : ServiceTestBase
{
    private readonly ChuongTrinhService _service;

    public ChuongTrinhServiceTests(TestDatabase database) : base(database)
    {
        _service = new ChuongTrinhService(Db);
    }

    [Fact]
    public async Task LayDanhSach_TcmrDauTien_CoSoMuiTrongLich()
    {
        var ds = await _service.LayDanhSachAsync();

        Assert.Equal(LoaiChuongTrinh.Tcmr, ds[0].LoaiChuongTrinh);
        Assert.True(ds[0].SoMuiTrongLich > 0);
        Assert.Contains(ds, c => c.LoaiChuongTrinh == LoaiChuongTrinh.DichVu);
    }

    [Fact]
    public async Task CapNhat_LuuThongTinMoi()
    {
        var dichVu = await Db.ChuongTrinhTiemChung.AsNoTracking().FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.DichVu);

        await _service.CapNhatAsync(dichVu.MaChuongTrinh,
            new CapNhatChuongTrinhRequest("Tiêm chủng dịch vụ (mới)", false, null, null, "Sở Y tế", "Mô tả", true));

        var sau = (await _service.LayDanhSachAsync()).Single(c => c.MaChuongTrinh == dichVu.MaChuongTrinh);
        Assert.Equal("Tiêm chủng dịch vụ (mới)", sau.TenChuongTrinh);
        Assert.Equal("Sở Y tế", sau.CoQuanBanHanh);
    }

    [Fact]
    public async Task CapNhat_TuoiTuLonHonTuoiDen_BaoLoi()
    {
        var tcmr = await Db.ChuongTrinhTiemChung.AsNoTracking().FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr);
        var req = new CapNhatChuongTrinhRequest(tcmr.TenChuongTrinh, true, 72, 0, null, null, true);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(tcmr.MaChuongTrinh, req));
    }

    [Fact]
    public async Task LayVaccineTcmr_ChiCoVaccineThuocTcmr()
    {
        var ds = await _service.LayVaccineTcmrAsync();

        Assert.Contains(ds, v => v.TenVaccine.StartsWith("BCG"));
        Assert.DoesNotContain(ds, v => v.TenVaccine.StartsWith("Hexaxim"));
    }
}
