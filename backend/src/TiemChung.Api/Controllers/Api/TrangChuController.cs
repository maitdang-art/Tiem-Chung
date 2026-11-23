using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TrangChu;
using TiemChung.Application.Services.ThongKe;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/trang-chu")]
public class TrangChuController(ITrangChuService trangChuService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<TrangChuResponse>> TongQuan(CancellationToken ct) =>
        ApiResponse<TrangChuResponse>.Ok(await trangChuService.LayTongQuanAsync(ct));
}
