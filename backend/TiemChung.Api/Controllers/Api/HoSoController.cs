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

    [HttpGet("{id}")]
    public async Task<ApiResponse<HoSoResponse>> Lay(string id, CancellationToken ct) =>
        ApiResponse<HoSoResponse>.Ok(await hoSoService.LayAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse<string>> Tao(LuuHoSoRequest request, CancellationToken ct) =>
        ApiResponse<string>.Ok(await hoSoService.TaoAsync(request, ct), "Đã thêm hồ sơ");

    /// <summary>Nhận hồ sơ đã đăng ký tại cơ sở y tế (chưa có tài khoản) về tài khoản này, giữ nguyên sổ tiêm.</summary>
    [HttpPost("lien-ket")]
    public async Task<ApiResponse<string>> LienKet(LienKetHoSoRequest request, CancellationToken ct) =>
        ApiResponse<string>.Ok(await hoSoService.LienKetAsync(request, ct), "Đã liên kết hồ sơ vào tài khoản");

    [HttpPut("{id}")]
    public async Task<ApiResponse<bool>> CapNhat(string id, LuuHoSoRequest request, CancellationToken ct)
    {
        await hoSoService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật hồ sơ");
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse<bool>> Xoa(string id, CancellationToken ct)
    {
        await hoSoService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa hồ sơ");
    }

    [HttpGet("{id}/so-tiem")]
    public async Task<ApiResponse<List<MuiDaTiemResponse>>> SoTiem(string id, CancellationToken ct) =>
        ApiResponse<List<MuiDaTiemResponse>>.Ok(await hoSoService.SoTiemAsync(id, ct));

    [HttpGet("{id}/lich-de-xuat")]
    public async Task<ApiResponse<List<MuiTiemDeXuatResponse>>> LichDeXuat(string id, CancellationToken ct) =>
        ApiResponse<List<MuiTiemDeXuatResponse>>.Ok(await hoSoService.LichDeXuatAsync(id, ct));
}
