using TiemChung.Application.Common.Ai;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

public class KhoTriThucServiceTests(TestDatabase database) : ServiceTestBase(database)
{
    private KhoTriThucService Service => new(Db, new FakeFileStorage(), new BoNhoChiMucTriThuc());

    [Theory]
    [InlineData("Sau tiêm bao lâu thì được về nhà?")]
    [InlineData("Trẻ bị sốt sau tiêm phải làm gì?")]
    public async Task TimVaccine_CauHoiChung_KhongKeoDanhMucVaccine(string cauHoi)
    {
        Assert.Empty(await Service.TimVaccineAsync(cauHoi));
    }

    [Theory]
    [InlineData("Giá vaccine Hexaxim bao nhiêu?", "Hexaxim")]
    [InlineData("Tiêm phòng sốt xuất huyết cho trẻ 5 tuổi được không?", "Qdenga")]
    [InlineData("Con tôi cần tiêm cúm không?", "Vaxigrip")]
    public async Task TimVaccine_CauHoiNhacTenVaccineHoacBenh_TraDungVaccine(string cauHoi, string tenVaccine)
    {
        var ketQua = await Service.TimVaccineAsync(cauHoi);

        Assert.Contains(ketQua, d => d.StartsWith(tenVaccine));
    }
}
