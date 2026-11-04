using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Cấu hình mô hình AI (luôn có đúng một cấu hình đang dùng).</summary>
[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/cau-hinh-ai")]
public class CauHinhAiController(ICauHinhAiService cauHinhAiService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<CauHinhAiResponse>>> LayDanhSach(CancellationToken ct) =>
        ApiResponse<List<CauHinhAiResponse>>.Ok(await cauHinhAiService.LayDanhSachAsync(ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(LuuCauHinhAiRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await cauHinhAiService.TaoAsync(request, ct), "Đã thêm cấu hình AI");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, LuuCauHinhAiRequest request, CancellationToken ct)
    {
        await cauHinhAiService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật cấu hình AI");
    }

    [HttpPut("{id:guid}/kich-hoat")]
    public async Task<ApiResponse<bool>> KichHoat(Guid id, CancellationToken ct)
    {
        await cauHinhAiService.KichHoatAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã chuyển sang dùng cấu hình này");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await cauHinhAiService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa cấu hình AI");
    }
}
