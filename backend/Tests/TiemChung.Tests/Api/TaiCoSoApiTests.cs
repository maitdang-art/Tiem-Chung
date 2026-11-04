using System.Net;
using System.Net.Http.Json;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using Xunit;

namespace TiemChung.Tests.Api;

/// <summary>Phân quyền theo vai trò của các API quy trình tại cơ sở (chạy qua JWT thật).</summary>
public class TaiCoSoApiTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    [Theory]
    [InlineData("0900000002", "/api/tiep-nhan")]
    [InlineData("0900000003", "/api/kham-sang-loc")]
    [InlineData("0900000004", "/api/tiem-chung")]
    [InlineData("0900000004", "/api/tiem-chung/theo-doi")]
    [InlineData("0900000003", "/api/tra-cuu-ho-so?filter=0900000005")]
    public async Task NhanVienDungVaiTro_GoiDuocApi(string soDienThoai, string url)
    {
        var client = await factory.ClientDaDangNhapAsync(soDienThoai);

        var res = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Theory]
    [InlineData("0900000003", "/api/tiep-nhan")]
    [InlineData("0900000002", "/api/kham-sang-loc")]
    [InlineData("0900000003", "/api/tiem-chung")]
    [InlineData("0900000005", "/api/tra-cuu-ho-so?filter=lan")]
    public async Task SaiVaiTro_Tra403(string soDienThoai, string url)
    {
        var client = await factory.ClientDaDangNhapAsync(soDienThoai);

        var res = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    [Fact]
    public async Task TraCuu_TraHoSoTheoSdtChuTaiKhoan()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000002");

        var body = await client.GetFromJsonAsync<ApiResponse<BasePaginationResponse<HoSoTraCuuResponse>>>(
            "/api/tra-cuu-ho-so?filter=0900000005");

        Assert.Contains(body!.Data!.Data, h => h.HoTen == "Trần Gia Bình");
    }
}
