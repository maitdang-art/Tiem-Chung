using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.DanhMuc;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Cơ sở y tế đang hoạt động (công khai).</summary>
[ApiController]
[AllowAnonymous]
[Route("api/co-so")]
public class CoSoController(ICoSoService coSoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<CoSoResponse>>> DangHoatDong(CancellationToken ct) =>
        ApiResponse<List<CoSoResponse>>.Ok(await coSoService.LayDangHoatDongAsync(ct));
}
