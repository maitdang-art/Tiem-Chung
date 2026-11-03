using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/ho-so")]
public class HoSoController(IHoSoService hoSoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<HoSoResponse>>> LayCuaToi(CancellationToken ct) =>
        ApiResponse<List<HoSoResponse>>.Ok(await hoSoService.LayCuaToiAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<HoSoResponse>> Lay(Guid id, CancellationToken ct) =>
        ApiResponse<HoSoResponse>.Ok(await hoSoService.LayAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(LuuHoSoRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await hoSoService.TaoAsync(request, ct), "Đã thêm hồ sơ");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, LuuHoSoRequest request, CancellationToken ct)
    {
        await hoSoService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật hồ sơ");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await hoSoService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa hồ sơ");
    }

    [HttpGet("{id:guid}/so-tiem")]
    public async Task<ApiResponse<List<MuiDaTiemResponse>>> SoTiem(Guid id, CancellationToken ct) =>
        ApiResponse<List<MuiDaTiemResponse>>.Ok(await hoSoService.SoTiemAsync(id, ct));

    [HttpGet("{id:guid}/lich-de-xuat")]
    public async Task<ApiResponse<List<MuiTiemDeXuatResponse>>> LichDeXuat(Guid id, CancellationToken ct) =>
        ApiResponse<List<MuiTiemDeXuatResponse>>.Ok(await hoSoService.LichDeXuatAsync(id, ct));
}
