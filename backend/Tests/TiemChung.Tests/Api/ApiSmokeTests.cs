using System.Net;
using System.Net.Http.Json;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using Xunit;

namespace TiemChung.Tests.Api;

public class ApiSmokeTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    [Fact]
    public async Task ChuaDangNhap_GoiApiCanQuyen_Tra401()
    {
        var res = await factory.CreateClient().GetAsync("/api/ho-so");

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task SaiMatKhau_TraApiErrorResponse()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/dang-nhap", new DangNhapRequest("0900000005", "sai"));
        var body = await res.Content.ReadFromJsonAsync<ApiErrorResponse>();

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        Assert.Equal("Sai tên đăng nhập hoặc mật khẩu.", body!.Message);
    }

    [Fact]
    public async Task DuLieuKhongHopLe_Tra400CoLoiTheoTruong()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000005");

        var res = await client.PostAsJsonAsync("/api/ho-so", new { hoTen = "", ngaySinh = "2020-01-01", gioiTinh = "X", quanHe = "CON" });
        var body = await res.Content.ReadFromJsonAsync<ApiErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Contains("gioiTinh", body!.Errors!.Keys);
    }

    [Fact]
    public async Task NguoiDan_XemHoSoCuaMinh()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000005");

        var body = await client.GetFromJsonAsync<ApiResponse<List<HoSoResponse>>>("/api/ho-so");

        Assert.True(body!.Success);
        Assert.Contains(body.Data!, h => h.HoTen == "Trần Gia An");
    }
}
