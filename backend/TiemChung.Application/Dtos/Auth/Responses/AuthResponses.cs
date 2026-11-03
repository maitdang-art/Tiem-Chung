namespace TiemChung.Application.Dtos.Auth.Responses;

public record NguoiDungResponse(
    Guid MaTaiKhoan, string HoTen, string SoDienThoai, string? Email, string? Cccd,
    string VaiTro, Guid? MaCoSo, string? TenCoSo);

public record TokenResponse(string AccessToken, DateTime AccessTokenHetHan, string RefreshToken, NguoiDungResponse NguoiDung);
