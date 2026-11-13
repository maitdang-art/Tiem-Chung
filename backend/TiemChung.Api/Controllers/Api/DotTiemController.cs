using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Quản trị đợt tiêm chủng mở rộng và mời tiêm.</summary>
[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/dot-tiem")]
public class DotTiemController(IDotTiemService dotTiemService, IMoiTiemService moiTiemService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<DotTiemResponse>>> LayDanhSach(
        [FromQuery] DotTiemQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<DotTiemResponse>>.Ok(await dotTiemService.LayDanhSachAsync(query, ct));

    [HttpGet("co-so")]
    public async Task<ApiResponse<List<CoSoLuaChonResponse>>> CoSo(CancellationToken ct) =>
        ApiResponse<List<CoSoLuaChonResponse>>.Ok(await dotTiemService.LayCoSoAsync(ct));

    [HttpGet("{id}")]
    public async Task<ApiResponse<DotTiemResponse>> Lay(string id, CancellationToken ct) =>
        ApiResponse<DotTiemResponse>.Ok(await dotTiemService.LayAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse<string>> Tao(LuuDotTiemRequest request, CancellationToken ct) =>
        ApiResponse<string>.Ok(await dotTiemService.TaoAsync(request, ct), "Đã tạo đợt tiêm");

    [HttpPut("{id}")]
    public async Task<ApiResponse<bool>> CapNhat(string id, LuuDotTiemRequest request, CancellationToken ct)
    {
        await dotTiemService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật đợt tiêm");
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse<bool>> Xoa(string id, CancellationToken ct)
    {
        await dotTiemService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa đợt tiêm");
    }

    [HttpPut("{id}/trang-thai")]
    public async Task<ApiResponse<bool>> DoiTrangThai(string id, DoiTrangThaiDotRequest request, CancellationToken ct)
    {
        await dotTiemService.DoiTrangThaiAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật trạng thái đợt tiêm");
    }

    [HttpGet("{id}/dang-ky")]
    public async Task<ApiResponse<BasePaginationResponse<DangKyDotResponse>>> DangKy(
        string id, [FromQuery] DangKyDotQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<DangKyDotResponse>>.Ok(await dotTiemService.LayDangKyAsync(id, query, ct));

    [HttpGet("{id}/moi-tiem")]
    public async Task<ApiResponse<XemTruocMoiTiemResponse>> XemTruocMoiTiem(string id, CancellationToken ct) =>
        ApiResponse<XemTruocMoiTiemResponse>.Ok(await moiTiemService.XemTruocAsync(id, ct));

    [HttpPost("{id}/moi-tiem")]
    public async Task<ApiResponse<int>> GuiMoiTiem(string id, CancellationToken ct)
    {
        var soTaiKhoan = await moiTiemService.GuiAsync(id, ct);
        return ApiResponse<int>.Ok(soTaiKhoan,
            soTaiKhoan == 0 ? "Không có tài khoản nào cần mời thêm" : $"Đã gửi lời mời tới {soTaiKhoan} tài khoản");
    }
}
