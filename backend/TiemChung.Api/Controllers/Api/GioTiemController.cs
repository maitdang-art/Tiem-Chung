using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.NguoiDan)]
[Route("api/gio-tiem")]
public class GioTiemController(IGioTiemService gioTiemService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<GioTiemHoSoResponse>>> LayCuaToi(CancellationToken ct) =>
        ApiResponse<List<GioTiemHoSoResponse>>.Ok(await gioTiemService.LayCuaToiAsync(ct));

    [HttpGet("so-luong")]
    public async Task<ApiResponse<int>> Dem(CancellationToken ct) =>
        ApiResponse<int>.Ok(await gioTiemService.DemAsync(ct));

    [HttpPost]
    public async Task<ApiResponse<bool>> Them(ThemVaoGioRequest request, CancellationToken ct)
    {
        await gioTiemService.ThemAsync(request, ct);
        return ApiResponse<bool>.Ok(true, "Đã thêm vào danh sách tiêm");
    }

    [HttpDelete("{maHoSo:guid}/{maVaccine:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid maHoSo, Guid maVaccine, CancellationToken ct)
    {
        await gioTiemService.XoaAsync(maHoSo, maVaccine, ct);
        return ApiResponse<bool>.Ok(true, "Đã bỏ vaccine khỏi danh sách tiêm");
    }
}
