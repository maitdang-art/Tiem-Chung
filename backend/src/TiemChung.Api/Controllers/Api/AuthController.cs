using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Dtos.Auth.Responses;
using TiemChung.Application.Services.NguoiDung;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, ICurrentUser currentUser) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("dang-nhap")]
    public async Task<ApiResponse<TokenResponse>> DangNhap(DangNhapRequest request, CancellationToken ct) =>
        ApiResponse<TokenResponse>.Ok(await authService.DangNhapAsync(request, ct), "Đăng nhập thành công");

    [AllowAnonymous]
    [HttpPost("lam-moi-token")]
    public async Task<ApiResponse<TokenResponse>> LamMoiToken(RefreshTokenRequest request, CancellationToken ct) =>
        ApiResponse<TokenResponse>.Ok(await authService.LamMoiTokenAsync(request.RefreshToken, ct));

    [AllowAnonymous]
    [HttpPost("dang-xuat")]
    public async Task<ApiResponse<bool>> DangXuat(RefreshTokenRequest request, CancellationToken ct)
    {
        await authService.DangXuatAsync(request.RefreshToken, ct);
        return ApiResponse<bool>.Ok(true, "Đã đăng xuất");
    }

    [AllowAnonymous]
    [HttpPost("dang-ky")]
    public async Task<ApiResponse<bool>> DangKy(DangKyRequest request, CancellationToken ct)
    {
        await authService.DangKyAsync(request, ct);
        return ApiResponse<bool>.Ok(true, "Đăng ký thành công. Vui lòng nhập mã OTP đã gửi qua email.");
    }

    [AllowAnonymous]
    [HttpPost("gui-lai-otp")]
    public async Task<ApiResponse<bool>> GuiLaiOtp(EmailRequest request, CancellationToken ct)
    {
        await authService.GuiLaiOtpKichHoatAsync(request.Email, ct);
        return ApiResponse<bool>.Ok(true, "Đã gửi lại mã OTP");
    }

    [AllowAnonymous]
    [HttpPost("xac-thuc-otp")]
    public async Task<ApiResponse<TokenResponse>> XacThucOtp(XacThucOtpRequest request, CancellationToken ct) =>
        ApiResponse<TokenResponse>.Ok(await authService.XacThucOtpAsync(request, ct), "Kích hoạt tài khoản thành công");

    [AllowAnonymous]
    [HttpPost("quen-mat-khau")]
    public async Task<ApiResponse<bool>> QuenMatKhau(EmailRequest request, CancellationToken ct)
    {
        await authService.QuenMatKhauAsync(request.Email, ct);
        return ApiResponse<bool>.Ok(true, "Đã gửi mã OTP đặt lại mật khẩu");
    }

    [AllowAnonymous]
    [HttpPost("dat-lai-mat-khau")]
    public async Task<ApiResponse<bool>> DatLaiMatKhau(DatLaiMatKhauRequest request, CancellationToken ct)
    {
        await authService.DatLaiMatKhauAsync(request, ct);
        return ApiResponse<bool>.Ok(true, "Đặt lại mật khẩu thành công");
    }

    [Authorize]
    [HttpGet("toi")]
    public async Task<ApiResponse<NguoiDungResponse>> Toi(CancellationToken ct) =>
        ApiResponse<NguoiDungResponse>.Ok(await authService.LayThongTinAsync(currentUser.Id, ct));

    [Authorize]
    [HttpPut("toi")]
    public async Task<ApiResponse<NguoiDungResponse>> CapNhatThongTin(CapNhatThongTinRequest request, CancellationToken ct) =>
        ApiResponse<NguoiDungResponse>.Ok(await authService.CapNhatThongTinAsync(currentUser.Id, request, ct), "Đã cập nhật thông tin");

    [Authorize]
    [HttpPut("doi-mat-khau")]
    public async Task<ApiResponse<bool>> DoiMatKhau(DoiMatKhauRequest request, CancellationToken ct)
    {
        await authService.DoiMatKhauAsync(currentUser.Id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đổi mật khẩu thành công, vui lòng đăng nhập lại");
    }
}
