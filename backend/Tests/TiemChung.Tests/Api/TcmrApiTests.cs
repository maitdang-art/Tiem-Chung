using System.Net;
using System.Net.Http.Json;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using Xunit;

namespace TiemChung.Tests.Api;

public class TcmrApiTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    [Fact]
    public async Task KhachVangLai_XemDotDangMo()
    {
        var body = await factory.CreateClient().GetFromJsonAsync<ApiResponse<List<DotTiemResponse>>>("/api/tcmr/dot");

        Assert.Contains(body!.Data!, d => d.TenDot.Contains("Trạm Y tế phường Thanh Khê"));
    }

    [Fact]
    public async Task NguoiDan_GoiApiQuanTriDotTiem_Tra403()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000005");

        var res = await client.GetAsync("/api/quan-tri/dot-tiem");

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    [Fact]
    public async Task NguoiDan_DangKyBeAnVaoDotMau()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000005");
        var dot = (await factory.CreateClient().GetFromJsonAsync<ApiResponse<List<DotTiemResponse>>>("/api/tcmr/dot"))!.Data!
            .First(d => d.TenDot.Contains("Trạm Y tế phường Thanh Khê"));
        var an = (await client.GetFromJsonAsync<ApiResponse<List<HoSoResponse>>>("/api/ho-so"))!.Data!.First(h => h.HoTen == "Trần Gia An");
        var maVaccine = dot.Vaccine.First(v => v.TenVaccine.StartsWith("Vắc xin 5 trong 1")).MaVaccine;

        var res = await client.PostAsJsonAsync($"/api/tcmr/dot/{dot.MaDot}/dang-ky", new DangKyDotRequest(an.MaHoSo, [maVaccine]));
        var body = await res.Content.ReadFromJsonAsync<ApiResponse<KetQuaDangKyTcmrResponse>>();

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.StartsWith("PDK-MR-", body!.Data!.SoDon);
    }
}
