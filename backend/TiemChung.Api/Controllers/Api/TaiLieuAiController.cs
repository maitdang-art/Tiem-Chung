using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Quản trị kho tri thức AI (tài liệu .txt/.md cho RAG).</summary>
[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/tai-lieu-ai")]
public class TaiLieuAiController(ITaiLieuAiService taiLieuAiService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<TaiLieuAiResponse>>> LayDanhSach(
        [FromQuery] TaiLieuAiQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<TaiLieuAiResponse>>.Ok(await taiLieuAiService.LayDanhSachAsync(query, ct));

    [HttpPost]
    [RequestSizeLimit(GioiHanChat.KichThuocTaiLieuToiDa + 64 * 1024)]
    public async Task<ApiResponse<Guid>> Tao(
        [FromForm] TaoTaiLieuAiRequest request, [Required(ErrorMessage = "Chọn tệp tài liệu.")] IFormFile file, CancellationToken ct)
    {
        await using var noiDung = file.OpenReadStream();
        return ApiResponse<Guid>.Ok(await taiLieuAiService.TaoAsync(request, file.FileName, noiDung, ct), "Đã thêm tài liệu");
    }

    [HttpPut("{id:guid}/trang-thai")]
    public async Task<ApiResponse<bool>> DoiTrangThai(Guid id, DoiTrangThaiTaiLieuRequest request, CancellationToken ct)
    {
        await taiLieuAiService.DoiTrangThaiAsync(id, request.TrangThai, ct);
        return ApiResponse<bool>.Ok(true, request.TrangThai ? "Đã bật tài liệu" : "Đã tắt tài liệu");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await taiLieuAiService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa tài liệu");
    }

    [HttpPost("nap-mau")]
    public async Task<ApiResponse<int>> NapTaiLieuMau(CancellationToken ct) =>
        ApiResponse<int>.Ok(await taiLieuAiService.NapTaiLieuMauAsync(ct), "Đã nạp tài liệu mẫu");

    /// <summary>Xem trước các đoạn tài liệu AI sẽ nhận được cho một câu hỏi.</summary>
    [HttpGet("tim-thu")]
    public async Task<ApiResponse<List<DoanTriThuc>>> TimThu(
        [FromQuery, Required(ErrorMessage = "Nhập câu hỏi."), StringLength(500)] string cauHoi, CancellationToken ct) =>
        ApiResponse<List<DoanTriThuc>>.Ok(await taiLieuAiService.TimThuAsync(cauHoi, ct));
}
