namespace TiemChung.Application.Dtos.TaiKhoan.Responses;

public record TaiKhoanResponse(
    Guid MaTaiKhoan, string HoTen, string SoDienThoai, string? Email, string? Cccd, string VaiTro, Guid? MaCoSo,
    string? TenCoSo, string TrangThai, DateTime NgayTao);
