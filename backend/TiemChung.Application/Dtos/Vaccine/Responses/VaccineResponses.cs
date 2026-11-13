namespace TiemChung.Application.Dtos.Vaccine.Responses;

public record NhomBenhTomTatResponse(string MaNhomBenh, string TenNhomBenh);

/// <summary>Một thẻ vaccine trong danh sách tìm kiếm.</summary>
public record VaccineTomTatResponse(
    string MaVaccine, string TenVaccine, string MaHang, string TenHang, string MaChuongTrinh, string TenChuongTrinh,
    string LoaiChuongTrinh, List<NhomBenhTomTatResponse> DsNhomBenh, int? DoTuoiTu, int? DoTuoiDen, int SoMui, decimal Gia,
    string? HinhAnh, bool TrangThai);

public record PhacDoResponse(string MaPhacDo, int MuiThu, int KhoangCachNgay, int? DoTuoiToiThieu, string? GhiChu);

public record VaccineChiTietResponse(
    string MaVaccine, string TenVaccine, string MaHang, string TenHang, string? QuocGiaHang, string MaChuongTrinh,
    string TenChuongTrinh, string LoaiChuongTrinh, string? NguonGoc, int? DoTuoiTu, int? DoTuoiDen, int SoMui, decimal Gia,
    string? ChongChiDinh, string? MoTa, string? HinhAnh, bool TrangThai,
    List<NhomBenhTomTatResponse> DsNhomBenh, List<PhacDoResponse> DsPhacDo,
    string DonViTinh, int SoLieuMoiDonVi, decimal LieuLuong, string DuongDung);
