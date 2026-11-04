using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/co-so")]
public class QuanTriCoSoController(ICoSoService coSoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<CoSoResponse>>> TatCa(CancellationToken ct) =>
        ApiResponse<List<CoSoResponse>>.Ok(await coSoService.LayTatCaAsync(ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(LuuCoSoRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await coSoService.TaoAsync(request, ct), "Đã thêm cơ sở y tế");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, LuuCoSoRequest request, CancellationToken ct)
    {
        await coSoService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật cơ sở y tế");
    }

    [HttpPut("{id:guid}/trang-thai")]
    public async Task<ApiResponse<bool>> DoiTrangThai(Guid id, DoiTrangThaiRequest request, CancellationToken ct)
    {
        await coSoService.DoiTrangThaiAsync(id, request.TrangThai, ct);
        return ApiResponse<bool>.Ok(true, request.TrangThai ? "Đã mở hoạt động cơ sở" : "Đã ngừng hoạt động cơ sở");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await coSoService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa cơ sở y tế");
    }
}
