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
[Route("api/quan-tri/khung-gio")]
public class QuanTriKhungGioController(IQuanLyKhungGioService khungGioService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<KhungGioResponse>>> DanhSach([FromQuery] KhungGioQuery query, CancellationToken ct) =>
        ApiResponse<List<KhungGioResponse>>.Ok(await khungGioService.LayDanhSachAsync(query, ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(TaoKhungGioRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await khungGioService.TaoAsync(request, ct), "Đã thêm khung giờ");

    [HttpPost("sinh-hang-loat")]
    public async Task<ApiResponse<SinhKhungGioResponse>> SinhHangLoat(SinhKhungGioRequest request, CancellationToken ct)
    {
        var ketQua = await khungGioService.SinhHangLoatAsync(request, ct);
        var message = $"Đã tạo {ketQua.SoDaTao} khung giờ" + (ketQua.SoBoQua > 0 ? $", bỏ qua {ketQua.SoBoQua} khung trùng hoặc đã qua" : "");
        return ApiResponse<SinhKhungGioResponse>.Ok(ketQua, message);
    }

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, CapNhatKhungGioRequest request, CancellationToken ct)
    {
        await khungGioService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật sức chứa");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await khungGioService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa khung giờ");
    }
}
