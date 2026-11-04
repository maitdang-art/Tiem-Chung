using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.GiaiThichLich;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Api.Controllers.Api;

/// <summary>AI tra cứu và giải thích lịch tiêm của một hồ sơ (lịch do Rule Engine tính).</summary>
[ApiController]
[Authorize]
[Route("api/ho-so/{maHoSo:guid}/giai-thich-lich")]
public class GiaiThichLichController(IGiaiThichLichService giaiThichLichService) : ControllerBase
{
    [HttpPost]
    public async Task<ApiResponse<GiaiThichLichResponse>> Tao(Guid maHoSo, TaoGiaiThichLichRequest request, CancellationToken ct) =>
        ApiResponse<GiaiThichLichResponse>.Ok(await giaiThichLichService.TaoAsync(maHoSo, request, ct));

    [HttpGet]
    public async Task<ApiResponse<List<GiaiThichLichResponse>>> LichSu(Guid maHoSo, CancellationToken ct) =>
        ApiResponse<List<GiaiThichLichResponse>>.Ok(await giaiThichLichService.LayLichSuAsync(maHoSo, ct));
}
