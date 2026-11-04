using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongKe;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/thong-ke")]
public class ThongKeController(IThongKeService thongKeService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<ThongKeResponse>> ThongKe([FromQuery] ThongKeQuery query, CancellationToken ct) =>
        ApiResponse<ThongKeResponse>.Ok(await thongKeService.LayThongKeAsync(query, ct));
}
