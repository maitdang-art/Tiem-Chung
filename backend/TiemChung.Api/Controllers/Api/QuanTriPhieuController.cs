using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanLyPhieu;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/phieu")]
public class QuanTriPhieuController(IQuanLyPhieuService quanLyPhieuService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<PhieuQuanTriResponse>>> DanhSach(
        [FromQuery] QuanLyPhieuQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<PhieuQuanTriResponse>>.Ok(await quanLyPhieuService.LayDanhSachAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<PhieuQuanTriChiTietResponse>> ChiTiet(Guid id, CancellationToken ct) =>
        ApiResponse<PhieuQuanTriChiTietResponse>.Ok(await quanLyPhieuService.LayChiTietAsync(id, ct));

    [HttpPut("{id:guid}/huy")]
    public async Task<ApiResponse<bool>> Huy(Guid id, HuyPhieuQuanTriRequest request, CancellationToken ct)
    {
        await quanLyPhieuService.HuyAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã hủy phiếu");
    }
}
