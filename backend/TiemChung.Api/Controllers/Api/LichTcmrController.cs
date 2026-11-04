using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/lich-tcmr")]
public class LichTcmrController(ILichTcmrService lichTcmrService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<LichTcmrResponse>>> LayDanhSach(CancellationToken ct) =>
        ApiResponse<List<LichTcmrResponse>>.Ok(await lichTcmrService.LayDanhSachAsync(ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(LuuLichTcmrRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await lichTcmrService.TaoAsync(request, ct), "Đã thêm mũi tiêm vào lịch TCMR");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, LuuLichTcmrRequest request, CancellationToken ct)
    {
        await lichTcmrService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật lịch TCMR");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await lichTcmrService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa mũi tiêm khỏi lịch TCMR");
    }
}
