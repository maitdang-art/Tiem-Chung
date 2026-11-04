namespace TiemChung.Application.Dtos.Vaccine.Responses;

public record NhomBenhTomTatResponse(Guid MaNhomBenh, string TenNhomBenh);

/// <summary>Một thẻ vaccine trong danh sách tìm kiếm.</summary>
public record VaccineTomTatResponse(
    Guid MaVaccine, string TenVaccine, Guid MaHang, string TenHang, Guid MaChuongTrinh, string TenChuongTrinh,
    string LoaiChuongTrinh, List<NhomBenhTomTatResponse> DsNhomBenh, int? DoTuoiTu, int? DoTuoiDen, int SoMui, decimal Gia,
    string? HinhAnh, bool TrangThai);

public record PhacDoResponse(Guid MaPhacDo, int MuiThu, int KhoangCachNgay, int? DoTuoiToiThieu, string? GhiChu);

public record VaccineChiTietResponse(
    Guid MaVaccine, string TenVaccine, Guid MaHang, string TenHang, string? QuocGiaHang, Guid MaChuongTrinh,
    string TenChuongTrinh, string LoaiChuongTrinh, string? NguonGoc, int? DoTuoiTu, int? DoTuoiDen, int SoMui, decimal Gia,
    string? ChongChiDinh, string? MoTa, string? HinhAnh, bool TrangThai,
    List<NhomBenhTomTatResponse> DsNhomBenh, List<PhacDoResponse> DsPhacDo);
