using TiemChung.Application.Services;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class TrangChuServiceTests(TestDatabase database) : ServiceTestBase(database)
{
    [Fact]
    public async Task LayTongQuan_TraSoLieuVaCoSoDangHoatDong()
    {
        var kq = await new TrangChuService(Db).LayTongQuanAsync();

        Assert.True(kq.SoVaccine > 0);
        Assert.True(kq.SoNhomBenh > 0);
        Assert.Equal(kq.SoCoSo, kq.DsCoSo.Count);
        Assert.Contains(kq.DsCoSo, c => c.LaTramYTe && c.MaCoSo.StartsWith("TYT-"));
        Assert.Contains(kq.DsCoSo, c => !c.LaTramYTe);
    }
}
