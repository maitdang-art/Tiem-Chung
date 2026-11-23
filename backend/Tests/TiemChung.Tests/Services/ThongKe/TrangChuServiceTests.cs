using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Services.ThongKe;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.ThongKe;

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

    [Fact]
    public async Task DuLieuMau_MaCoSoDungLoai_VaCoSoNaoCungCoLeTan()
    {
        var dsCoSo = await Db.CoSoYTe.AsNoTracking().ToListAsync();

        // "Sơn Trà" bỏ dấu có chứa "TRA M…" – không được nhầm là trạm y tế
        Assert.StartsWith("TT-", dsCoSo.Single(c => c.TenCoSo.Contains("Sơn Trà")).MaCoSo);
        Assert.All(dsCoSo, c => Assert.Equal(c.TenCoSo.StartsWith("Trạm"), c.MaCoSo.StartsWith("TYT-")));
        foreach (var cs in dsCoSo)
            Assert.True(await Db.TaiKhoan.AnyAsync(t => t.MaCoSo == cs.MaCoSo && t.VaiTro.TenVaiTro == VaiTros.LeTanThuNgan),
                $"{cs.TenCoSo} chưa có lễ tân");
    }
}
