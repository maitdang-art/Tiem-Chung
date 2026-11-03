namespace TiemChung.Application.Dtos.HoSo.Responses;

public record HoSoResponse(
    Guid MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string GioiTinh, string QuanHe,
    string? Cccd, string? DiaChi, string? TienSuBenh, string? DiUng, DateTime NgayTao);

/// <summary>Một dòng trong sổ tiêm chủng điện tử.</summary>
public record MuiDaTiemResponse(
    Guid MaLichSu, Guid MaVaccine, string TenVaccine, int MuiThu, DateTime NgayTiem, string? SoLo, string? TenCoSo,
    string? ViTriTiem, DateOnly? NgayHenMuiTiep, string TrangThai);
