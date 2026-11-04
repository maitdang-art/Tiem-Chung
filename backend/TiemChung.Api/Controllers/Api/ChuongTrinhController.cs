using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/chuong-trinh")]
public class ChuongTrinhController(IChuongTrinhService chuongTrinhService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<ChuongTrinhResponse>>> LayDanhSach(CancellationToken ct) =>
        ApiResponse<List<ChuongTrinhResponse>>.Ok(await chuongTrinhService.LayDanhSachAsync(ct));

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, CapNhatChuongTrinhRequest request, CancellationToken ct)
    {
        await chuongTrinhService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật chương trình");
    }

    [HttpGet("tcmr/vaccine")]
    public async Task<ApiResponse<List<VaccineTcmrResponse>>> VaccineTcmr(CancellationToken ct) =>
        ApiResponse<List<VaccineTcmrResponse>>.Ok(await chuongTrinhService.LayVaccineTcmrAsync(ct));
}
