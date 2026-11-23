using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.DanhMuc;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Danh mục công khai dùng cho bộ lọc, ô chọn.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/danh-muc")]
public class DanhMucController(IDanhMucService danhMucService) : ControllerBase
{
    [HttpGet("nhom-benh")]
    public async Task<ApiResponse<List<NhomBenhResponse>>> NhomBenh(CancellationToken ct) =>
        ApiResponse<List<NhomBenhResponse>>.Ok(await danhMucService.LayNhomBenhAsync(ct));

    [HttpGet("hang-san-xuat")]
    public async Task<ApiResponse<List<HangSanXuatResponse>>> HangSanXuat(CancellationToken ct) =>
        ApiResponse<List<HangSanXuatResponse>>.Ok(await danhMucService.LayHangSanXuatAsync(ct));

    [HttpGet("chuong-trinh")]
    public async Task<ApiResponse<List<ChuongTrinhResponse>>> ChuongTrinh(CancellationToken ct) =>
        ApiResponse<List<ChuongTrinhResponse>>.Ok(await danhMucService.LayChuongTrinhAsync(ct));
}
