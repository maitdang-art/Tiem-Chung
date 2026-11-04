using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.NguoiDan)]
[Route("api/phieu-cua-toi")]
public class PhieuCuaToiController(IPhieuCuaToiService phieuService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<PhieuTomTatResponse>>> LayDanhSach(
        [FromQuery] PhieuCuaToiQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<PhieuTomTatResponse>>.Ok(await phieuService.LayDanhSachAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<PhieuChiTietResponse>> LayChiTiet(Guid id, CancellationToken ct) =>
        ApiResponse<PhieuChiTietResponse>.Ok(await phieuService.LayChiTietAsync(id, ct));

    [HttpPut("{id:guid}/doi-lich")]
    public async Task<ApiResponse<bool>> DoiLich(Guid id, DoiLichHenRequest request, CancellationToken ct)
    {
        await phieuService.DoiLichHenAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã đổi lịch hẹn, phiếu đang chờ cơ sở duyệt lại");
    }

    [HttpPut("{id:guid}/huy")]
    public async Task<ApiResponse<bool>> Huy(Guid id, HuyPhieuRequest request, CancellationToken ct)
    {
        await phieuService.HuyAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã hủy phiếu đăng ký");
    }
}
