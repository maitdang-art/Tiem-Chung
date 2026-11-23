using System.ComponentModel.DataAnnotations;

namespace TiemChung.Application.Dtos.Auth.Requests;

/// <summary>Đăng nhập bằng số điện thoại, email hoặc CCCD.</summary>
public record DangNhapRequest(
    [Required(ErrorMessage = "Nhập số điện thoại / email / CCCD.")] string TenDangNhap,
    [Required(ErrorMessage = "Nhập mật khẩu.")] string MatKhau);

public record RefreshTokenRequest([Required] string RefreshToken);

public record DangKyRequest(
    [Required, StringLength(100)] string HoTen,
    [Required, RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 số, bắt đầu bằng 0.")] string SoDienThoai,
    [Required, EmailAddress(ErrorMessage = "Email không hợp lệ.")] string Email,
    [Required, MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")] string MatKhau);

public record XacThucOtpRequest(
    [Required, EmailAddress] string Email,
    [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "Mã OTP gồm 6 chữ số.")] string MaOtp);

public record EmailRequest([Required, EmailAddress(ErrorMessage = "Email không hợp lệ.")] string Email);

public record DatLaiMatKhauRequest(
    [Required, EmailAddress] string Email,
    [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "Mã OTP gồm 6 chữ số.")] string MaOtp,
    [Required, MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")] string MatKhauMoi);

public record DoiMatKhauRequest(
    [Required] string MatKhauCu,
    [Required, MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")] string MatKhauMoi);

public record CapNhatThongTinRequest(
    [Required, StringLength(100)] string HoTen,
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")] string? Email,
    [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD gồm 12 chữ số.")] string? Cccd);
