using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Tìm hồ sơ người tiêm; chi tiết, sổ tiêm và lịch đề xuất dùng lại các API /api/ho-so/{id}.</summary>
[ApiController]
[Authorize(Roles = VaiTros.NhanVien)]
[Route("api/tra-cuu-ho-so")]
public class TraCuuHoSoController(ITraCuuHoSoService traCuuHoSoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<HoSoTraCuuResponse>>> TimKiem([FromQuery] BaseQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<HoSoTraCuuResponse>>.Ok(await traCuuHoSoService.TimKiemAsync(query, ct));
}
