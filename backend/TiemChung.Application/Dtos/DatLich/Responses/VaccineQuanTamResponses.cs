namespace TiemChung.Application.Dtos.DatLich.Responses;

public record VaccineQuanTamResponse(
    string MaVaccine, string TenVaccine, string? HinhAnh, decimal Gia, string LoaiChuongTrinh, DateTime NgayThem);
