using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.BacSi)]
[Route("api/kham-sang-loc")]
public class KhamSangLocController(IKhamSangLocService khamSangLocService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<PhieuTaiCoSoResponse>>> HangCho([FromQuery] string? filter, CancellationToken ct) =>
        ApiResponse<List<PhieuTaiCoSoResponse>>.Ok(await khamSangLocService.HangChoAsync(filter, ct));

    [HttpGet("{maPhieu:guid}")]
    public async Task<ApiResponse<PhieuKhamResponse>> Lay(Guid maPhieu, CancellationToken ct) =>
        ApiResponse<PhieuKhamResponse>.Ok(await khamSangLocService.LayAsync(maPhieu, ct));

    [HttpPost("{maPhieu:guid}")]
    public async Task<ApiResponse<Guid>> Kham(Guid maPhieu, KhamSangLocRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await khamSangLocService.KhamAsync(maPhieu, request, ct), "Đã lưu kết quả khám sàng lọc");
}
