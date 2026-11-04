using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiKhoan.Requests;
using TiemChung.Application.Dtos.TaiKhoan.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/tai-khoan")]
public class QuanTriTaiKhoanController(IQuanLyTaiKhoanService taiKhoanService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<TaiKhoanResponse>>> DanhSach(
        [FromQuery] TaiKhoanQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<TaiKhoanResponse>>.Ok(await taiKhoanService.LayDanhSachAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<TaiKhoanResponse>> ChiTiet(Guid id, CancellationToken ct) =>
        ApiResponse<TaiKhoanResponse>.Ok(await taiKhoanService.LayAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(TaoTaiKhoanRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await taiKhoanService.TaoAsync(request, ct), "Đã tạo tài khoản");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, CapNhatTaiKhoanRequest request, CancellationToken ct)
    {
        await taiKhoanService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật tài khoản");
    }

    [HttpPut("{id:guid}/khoa")]
    public async Task<ApiResponse<bool>> Khoa(Guid id, CancellationToken ct)
    {
        await taiKhoanService.KhoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã khóa tài khoản");
    }

    [HttpPut("{id:guid}/mo-khoa")]
    public async Task<ApiResponse<bool>> MoKhoa(Guid id, CancellationToken ct)
    {
        await taiKhoanService.MoKhoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã mở khóa tài khoản");
    }

    [HttpPut("{id:guid}/dat-lai-mat-khau")]
    public async Task<ApiResponse<bool>> DatLaiMatKhau(Guid id, DatLaiMatKhauTaiKhoanRequest request, CancellationToken ct)
    {
        await taiKhoanService.DatLaiMatKhauAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã đặt lại mật khẩu");
    }
}
