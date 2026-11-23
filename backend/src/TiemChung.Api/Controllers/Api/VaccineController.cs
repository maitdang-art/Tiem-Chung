using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Vaccine.Requests;
using TiemChung.Application.Dtos.Vaccine.Responses;
using TiemChung.Application.Services.DanhMuc;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Tra cứu vaccine công khai (không cần đăng nhập).</summary>
[ApiController]
[AllowAnonymous]
[Route("api/vaccine")]
public class VaccineController(IVaccineService vaccineService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>> TimKiem(
        [FromQuery] VaccineQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>.Ok(await vaccineService.TimKiemAsync(query, ct));

    [HttpGet("{id}")]
    public async Task<ApiResponse<VaccineChiTietResponse>> ChiTiet(string id, CancellationToken ct) =>
        ApiResponse<VaccineChiTietResponse>.Ok(await vaccineService.LayChiTietAsync(id, ct));
}
