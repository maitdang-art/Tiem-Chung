using TiemChung.Application.Common.Models;
using TiemChung.Application.Services.HoSo;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.HoSo;

public class TraCuuHoSoServiceTests : ServiceTestBase
{
    private readonly TraCuuHoSoService _service;

    public TraCuuHoSoServiceTests(TestDatabase database) : base(database)
    {
        _service = new TraCuuHoSoService(Db);
    }

    [Fact]
    public async Task TimKiem_TheoSdtChuTaiKhoan_TraMoiHoSoCuaGiaDinh()
    {
        var kq = await _service.TimKiemAsync(new BaseQuery { Filter = "0900000005" });

        Assert.Equal(3, kq.TotalCount);
        Assert.All(kq.Data, h => Assert.Equal("Nguyễn Thị Lan", h.TenLienHe));
    }

    [Fact]
    public async Task TimKiem_TheoTenKhongPhanBietHoaThuong()
    {
        var kq = await _service.TimKiemAsync(new BaseQuery { Filter = "trần gia an" });

        var hoSo = Assert.Single(kq.Data);
        Assert.Equal("Trần Gia An", hoSo.HoTen);
        Assert.Equal(2, hoSo.TuoiThang);
    }

    [Fact]
    public async Task TimKiem_TheoCccd()
    {
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var cccd = $"0480{Random.Shared.Next(10_000_000, 99_999_999)}";
        Db.HoSoBenhNhan.Attach(hoSo).Entity.SoDinhDanh = cccd;
        await Db.SaveChangesAsync();

        var kq = await _service.TimKiemAsync(new BaseQuery { Filter = cccd });

        Assert.Equal(hoSo.MaHoSo, Assert.Single(kq.Data).MaHoSo);
    }

    [Fact]
    public async Task TimKiem_TuKhoaRong_KhongLietKeHoSo()
    {
        var kq = await _service.TimKiemAsync(new BaseQuery { Filter = "  " });

        Assert.Equal(0, kq.TotalCount);
        Assert.Empty(kq.Data);
    }
}
