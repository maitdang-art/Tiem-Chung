using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.LeTanThuNgan)]
[Route("api/tiep-nhan")]
public class TiepNhanController(ITiepNhanService tiepNhanService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<PhieuTaiCoSoResponse>>> DanhSach(
        [FromQuery] PhieuTaiCoSoQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<PhieuTaiCoSoResponse>>.Ok(await tiepNhanService.DanhSachAsync(query, ct));

    [HttpGet("dem-theo-trang-thai")]
    public async Task<ApiResponse<Dictionary<string, int>>> DemTheoTrangThai(
        [FromQuery] DateOnly? ngay, [FromQuery] string? filter, CancellationToken ct) =>
        ApiResponse<Dictionary<string, int>>.Ok(await tiepNhanService.DemTheoTrangThaiAsync(ngay, filter, ct));

    [HttpGet("khung-gio-hom-nay")]
    public async Task<ApiResponse<List<KhungGioHomNayResponse>>> KhungGioHomNay(CancellationToken ct) =>
        ApiResponse<List<KhungGioHomNayResponse>>.Ok(await tiepNhanService.KhungGioHomNayAsync(ct));

    [HttpGet("{id}")]
    public async Task<ApiResponse<PhieuTaiCoSoResponse>> Lay(string id, CancellationToken ct) =>
        ApiResponse<PhieuTaiCoSoResponse>.Ok(await tiepNhanService.LayAsync(id, ct));

    [HttpPost("{id}/check-in")]
    public async Task<ApiResponse<bool>> CheckIn(string id, CancellationToken ct)
    {
        await tiepNhanService.CheckInAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã check-in, chuyển sang chờ khám");
    }

    [HttpPost("{id}/huy")]
    public async Task<ApiResponse<bool>> Huy(string id, HuyPhieuTaiCoSoRequest request, CancellationToken ct)
    {
        await tiepNhanService.HuyAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã hủy lịch hẹn");
    }

    [HttpPost("ho-so")]
    public async Task<ApiResponse<HoSoResponse>> TaoHoSo(TaoHoSoTaiQuayRequest request, CancellationToken ct) =>
        ApiResponse<HoSoResponse>.Ok(await tiepNhanService.TaoHoSoTaiQuayAsync(request, ct), "Đã tạo hồ sơ");

    [HttpPost("dang-ky")]
    public async Task<ApiResponse<DangKyTaiQuayResponse>> DangKy(DangKyTaiQuayRequest request, CancellationToken ct) =>
        ApiResponse<DangKyTaiQuayResponse>.Ok(await tiepNhanService.DangKyTaiQuayAsync(request, ct), "Đã đăng ký tại quầy, chuyển sang chờ khám");
}
