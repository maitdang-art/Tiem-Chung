using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Dtos.Auth.Responses;

namespace TiemChung.Application.Services.Interfaces;

public interface IAuthService
{
    Task<TokenResponse> DangNhapAsync(DangNhapRequest request, CancellationToken ct = default);
    Task<TokenResponse> LamMoiTokenAsync(string refreshToken, CancellationToken ct = default);
    Task DangXuatAsync(string refreshToken, CancellationToken ct = default);
    Task<NguoiDungResponse> LayThongTinAsync(Guid maTaiKhoan, CancellationToken ct = default);

    /// <summary>Tạo tài khoản người dân (chưa kích hoạt) và gửi OTP qua email.</summary>
    Task DangKyAsync(DangKyRequest request, CancellationToken ct = default);
    Task GuiLaiOtpKichHoatAsync(string email, CancellationToken ct = default);
    Task<TokenResponse> XacThucOtpAsync(XacThucOtpRequest request, CancellationToken ct = default);
    Task QuenMatKhauAsync(string email, CancellationToken ct = default);
    Task DatLaiMatKhauAsync(DatLaiMatKhauRequest request, CancellationToken ct = default);

    Task DoiMatKhauAsync(Guid maTaiKhoan, DoiMatKhauRequest request, CancellationToken ct = default);
    Task<NguoiDungResponse> CapNhatThongTinAsync(Guid maTaiKhoan, CapNhatThongTinRequest request, CancellationToken ct = default);
}
