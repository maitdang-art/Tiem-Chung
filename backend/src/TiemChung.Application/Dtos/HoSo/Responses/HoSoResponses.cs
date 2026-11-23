namespace TiemChung.Application.Dtos.HoSo.Responses;

public record HoSoResponse(
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string GioiTinh, string QuanHe,
    string? SoDinhDanh, string? DiaChi, string? TienSuBenh, string? DiUng, DateTime NgayTao,
    string? HoTenNguoiLienHe = null, string? SdtNguoiLienHe = null, string? MaPhuongXa = null);

/// <summary>Một dòng trong sổ tiêm chủng điện tử.</summary>
public record MuiDaTiemResponse(
    string MaLichSu, string MaVaccine, string TenVaccine, int MuiThu, DateTime NgayTiem, string? SoLo, string? TenCoSo,
    string? ViTriTiem, DateOnly? NgayHenMuiTiep, string TrangThai);
