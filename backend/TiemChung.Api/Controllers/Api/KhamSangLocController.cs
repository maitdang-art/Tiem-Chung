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

    [HttpGet("{maPhieu}")]
    public async Task<ApiResponse<PhieuKhamResponse>> Lay(string maPhieu, CancellationToken ct) =>
        ApiResponse<PhieuKhamResponse>.Ok(await khamSangLocService.LayAsync(maPhieu, ct));

    [HttpPost("{maPhieu}")]
    public async Task<ApiResponse<string>> Kham(string maPhieu, KhamSangLocRequest request, CancellationToken ct) =>
        ApiResponse<string>.Ok(await khamSangLocService.KhamAsync(maPhieu, request, ct), "Đã lưu kết quả khám sàng lọc");
}
