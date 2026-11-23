using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.PhuongXa;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/phuong-xa")]
public class PhuongXaController(IPhuongXaService phuongXaService) : ControllerBase
{
    /// <summary>Danh mục phường/xã Đà Nẵng – dữ liệu tĩnh nên cho trình duyệt lưu đệm 1 ngày.</summary>
    [HttpGet]
    [ResponseCache(Duration = 86400)]
    public async Task<ApiResponse<List<PhuongXaResponse>>> DanhSach(CancellationToken ct) =>
        ApiResponse<List<PhuongXaResponse>>.Ok(await phuongXaService.LayDanhSachAsync(ct));
}
