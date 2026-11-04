using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Dtos.Vaccine.Responses;
using Xunit;

namespace TiemChung.Tests.Api;

/// <summary>Phân quyền của module danh mục: tra cứu công khai, quản trị chỉ dành cho quản trị viên.</summary>
public class DanhMucApiTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    [Fact]
    public async Task KhachVangLai_TraCuuVaccineVaDanhMuc()
    {
        var client = factory.CreateClient();

        var vaccine = await client.GetFromJsonAsync<ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>>(
            "/api/vaccine?loaiChuongTrinh=DICH_VU&tuoiThang=12");
        var coSo = await client.GetFromJsonAsync<ApiResponse<List<CoSoResponse>>>("/api/co-so");
        var nhomBenh = await client.GetFromJsonAsync<ApiResponse<List<NhomBenhResponse>>>("/api/danh-muc/nhom-benh");

        Assert.NotEmpty(vaccine!.Data!.Data);
        Assert.All(vaccine.Data.Data, v => Assert.Equal("DICH_VU", v.LoaiChuongTrinh));
        Assert.NotEmpty(coSo!.Data!);
        Assert.NotEmpty(nhomBenh!.Data!);

        var chiTiet = await client.GetFromJsonAsync<ApiResponse<VaccineChiTietResponse>>($"/api/vaccine/{vaccine.Data.Data[0].MaVaccine}");
        Assert.NotEmpty(chiTiet!.Data!.DsPhacDo);
    }

    [Theory]
    [InlineData("/api/quan-tri/vaccine")]
    [InlineData("/api/quan-tri/tai-khoan")]
    [InlineData("/api/quan-tri/thong-ke")]
    [InlineData("/api/quan-tri/kho-vaccine")]
    public async Task NhanVien_GoiApiQuanTri_Tra403(string url)
    {
        var client = await factory.ClientDaDangNhapAsync("0900000002");

        var res = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    [Fact]
    public async Task QuanTri_XemThongKeVaTaiAnhVaccine()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000001");
        var thongKe = await client.GetAsync("/api/quan-tri/thong-ke");
        var ds = await client.GetFromJsonAsync<ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>>("/api/quan-tri/vaccine");

        using var form = new MultipartFormDataContent();
        var tep = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47]);
        tep.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(tep, "tep", "anh.png");
        var res = await client.PostAsync($"/api/quan-tri/vaccine/{ds!.Data!.Data[0].MaVaccine}/hinh-anh", form);
        var body = await res.Content.ReadFromJsonAsync<ApiResponse<string>>();

        Assert.Equal(HttpStatusCode.OK, thongKe.StatusCode);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.StartsWith("uploads/vaccine/", body!.Data);
    }
}
