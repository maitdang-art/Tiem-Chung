using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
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

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<PhieuTaiCoSoResponse>> Lay(Guid id, CancellationToken ct) =>
        ApiResponse<PhieuTaiCoSoResponse>.Ok(await tiepNhanService.LayAsync(id, ct));

    [HttpPost("{id:guid}/duyet")]
    public async Task<ApiResponse<bool>> Duyet(Guid id, CancellationToken ct)
    {
        await tiepNhanService.DuyetAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã duyệt phiếu");
    }

    [HttpPost("{id:guid}/tu-choi")]
    public async Task<ApiResponse<bool>> TuChoi(Guid id, TuChoiPhieuRequest request, CancellationToken ct)
    {
        await tiepNhanService.TuChoiAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã từ chối phiếu");
    }

    [HttpPost("{id:guid}/yeu-cau-bo-sung")]
    public async Task<ApiResponse<bool>> YeuCauBoSung(Guid id, TuChoiPhieuRequest request, CancellationToken ct)
    {
        await tiepNhanService.YeuCauBoSungAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã gửi yêu cầu bổ sung cho người dân");
    }

    [HttpPost("{id:guid}/check-in")]
    public async Task<ApiResponse<bool>> CheckIn(Guid id, CancellationToken ct)
    {
        await tiepNhanService.CheckInAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã check-in, chuyển sang chờ khám");
    }
}
