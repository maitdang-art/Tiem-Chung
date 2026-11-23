namespace TiemChung.Application.Dtos.TaiKhoan.Responses;

public record TaiKhoanResponse(
    string MaTaiKhoan, string HoTen, string SoDienThoai, string? Email, string? Cccd, string VaiTro, string? MaCoSo,
    string? TenCoSo, string TrangThai, DateTime NgayTao);
