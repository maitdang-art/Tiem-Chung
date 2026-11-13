namespace TiemChung.Application.Dtos.KhoVaccine.Responses;

public record LoVaccineResponse(
    string MaLo, string MaVaccine, string TenVaccine, string MaCoSo, string TenCoSo, string SoLo, DateOnly? NgaySanXuat,
    DateOnly HanSuDung, DateOnly NgayNhap, string NguonCap, int SoLuongNhap, int SoLuongTon, string? QuyCachDongGoi,
    int SoLieuMoiLo, bool DaHetHan, bool SapHetHan, bool DaDung);

/// <summary>Tổng tồn còn hạn của một vaccine tại một cơ sở.</summary>
public record TonKhoThapResponse(string MaVaccine, string TenVaccine, string MaCoSo, string TenCoSo, int SoLuongTon);

public record CanhBaoKhoResponse(
    int SoLoSapHetHan, int SoLoDaHetHan, int SoLoHetHang, List<TonKhoThapResponse> DsTonThap, List<LoVaccineResponse> DsLoCanXuLy);
