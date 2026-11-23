namespace TiemChung.Application.Dtos.Auth.Responses;

public record NguoiDungResponse(
    string MaTaiKhoan, string HoTen, string SoDienThoai, string? Email, string? Cccd,
    string VaiTro, string? MaCoSo, string? TenCoSo);

public record TokenResponse(string AccessToken, DateTime AccessTokenHetHan, string RefreshToken, NguoiDungResponse NguoiDung);
