using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Domain.Constants;
using TiemChung.Infrastructure.Data;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Api;

/// <summary>Luồng đầy đủ qua HTTP: giỏ → đặt lịch → thanh toán bằng cổng giả lập (chưa cấu hình VnPay) → xác nhận.</summary>
public class DatLichApiTests(ApiTestFactory factory) : IClassFixture<ApiTestFactory>
{
    [Fact]
    public async Task NguoiDan_DatLichRoiThanhToanGiaLap_PhieuDaThanhToan()
    {
        var client = await factory.ClientDaDangNhapAsync("0900000005");
        var hoSo = (await client.GetFromJsonAsync<ApiResponse<List<HoSoResponse>>>("/api/ho-so"))!.Data!
            .First(h => h.QuanHe == QuanHe.BanThan);
        string maVaccine;
        using (var scope = factory.Services.CreateScope())
            maVaccine = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Vaccine
                .Where(v => v.TenVaccine.StartsWith("Vaxigrip")).Select(v => v.MaVaccine).FirstAsync();

        (await client.PostAsJsonAsync("/api/gio-tiem", new ThemVaoGioRequest(hoSo.MaHoSo, maVaccine))).EnsureSuccessStatusCode();
        var coSo = (await client.GetFromJsonAsync<ApiResponse<List<CoSoDatLichResponse>>>("/api/dat-lich/co-so"))!.Data!.First();
        var khungGio = (await client.GetFromJsonAsync<ApiResponse<List<KhungGioTrongResponse>>>(
            $"/api/dat-lich/co-so/{coSo.MaCoSo}/khung-gio"))!.Data!.First(k => k.ConLai > 0);
        var datLich = await client.PostAsJsonAsync("/api/dat-lich", new DatLichRequest(hoSo.MaHoSo, [maVaccine], khungGio.MaKhungGio));
        var phieu = (await datLich.Content.ReadFromJsonAsync<ApiResponse<DatLichResponse>>())!.Data!;

        var tao = await client.PostAsync($"/api/thanh-toan-online/{phieu.MaPhieu}", null);
        var giaoDich = (await tao.Content.ReadFromJsonAsync<ApiResponse<TaoThanhToanResponse>>())!.Data!;
        var xacNhan = await factory.CreateClient().PostAsJsonAsync(
            "/api/thanh-toan-online/xac-nhan", new XacNhanThanhToanRequest(VnPayThu.DocThamSo(giaoDich.UrlThanhToan)));
        var ketQua = (await xacNhan.Content.ReadFromJsonAsync<ApiResponse<KetQuaThanhToanResponse>>())!.Data!;
        var chiTiet = (await client.GetFromJsonAsync<ApiResponse<PhieuChiTietResponse>>($"/api/phieu-cua-toi/{phieu.MaPhieu}"))!.Data!;

        Assert.Contains("giả lập", giaoDich.TenCong);
        Assert.Equal(TrangThaiThanhToan.ThanhCong, ketQua.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, chiTiet.TrangThaiThanhToan);
        Assert.False(chiTiet.DuocThanhToan);
    }

    [Fact]
    public async Task VnPayIpn_SaiChuKy_TraDungDinhDangVnPay()
    {
        var res = await factory.CreateClient().GetAsync("/api/thanh-toan-online/vnpay-ipn?vnp_TxnRef=abc&vnp_SecureHash=sai");
        using var json = JsonDocument.Parse(await res.Content.ReadAsStringAsync());

        Assert.Equal("97", json.RootElement.GetProperty("RspCode").GetString());
    }
}
