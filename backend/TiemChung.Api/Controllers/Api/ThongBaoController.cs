using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/thong-bao")]
public class ThongBaoController(IThongBaoService thongBaoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<ThongBaoResponse>>> LayCuaToi([FromQuery] ThongBaoQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<ThongBaoResponse>>.Ok(await thongBaoService.LayCuaToiAsync(query, ct));

    [HttpGet("chua-doc")]
    public async Task<ApiResponse<int>> DemChuaDoc(CancellationToken ct) =>
        ApiResponse<int>.Ok(await thongBaoService.DemChuaDocAsync(ct));

    [HttpPut("{id:guid}/da-doc")]
    public async Task<ApiResponse<bool>> DanhDauDaDoc(Guid id, CancellationToken ct)
    {
        await thongBaoService.DanhDauDaDocAsync(id, ct);
        return ApiResponse<bool>.Ok(true);
    }

    [HttpPut("da-doc-tat-ca")]
    public async Task<ApiResponse<bool>> DanhDauTatCa(CancellationToken ct)
    {
        await thongBaoService.DanhDauTatCaDaDocAsync(ct);
        return ApiResponse<bool>.Ok(true);
    }
}
