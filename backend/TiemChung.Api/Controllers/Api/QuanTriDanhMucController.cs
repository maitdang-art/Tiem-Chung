using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Quản trị hãng sản xuất và nhóm bệnh (xem danh sách ở api/danh-muc).</summary>
[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri")]
public class QuanTriDanhMucController(IDanhMucService danhMucService) : ControllerBase
{
    // ---------------- Hãng sản xuất ----------------

    [HttpPost("hang-san-xuat")]
    public async Task<ApiResponse<Guid>> TaoHang(LuuHangSanXuatRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await danhMucService.TaoHangAsync(request, ct), "Đã thêm hãng sản xuất");

    [HttpPut("hang-san-xuat/{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhatHang(Guid id, LuuHangSanXuatRequest request, CancellationToken ct)
    {
        await danhMucService.CapNhatHangAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật hãng sản xuất");
    }

    [HttpDelete("hang-san-xuat/{id:guid}")]
    public async Task<ApiResponse<bool>> XoaHang(Guid id, CancellationToken ct)
    {
        await danhMucService.XoaHangAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa hãng sản xuất");
    }

    // ---------------- Nhóm bệnh ----------------

    [HttpPost("nhom-benh")]
    public async Task<ApiResponse<Guid>> TaoNhomBenh(LuuNhomBenhRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await danhMucService.TaoNhomBenhAsync(request, ct), "Đã thêm nhóm bệnh");

    [HttpPut("nhom-benh/{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhatNhomBenh(Guid id, LuuNhomBenhRequest request, CancellationToken ct)
    {
        await danhMucService.CapNhatNhomBenhAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật nhóm bệnh");
    }

    [HttpDelete("nhom-benh/{id:guid}")]
    public async Task<ApiResponse<bool>> XoaNhomBenh(Guid id, CancellationToken ct)
    {
        await danhMucService.XoaNhomBenhAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa nhóm bệnh");
    }
}
