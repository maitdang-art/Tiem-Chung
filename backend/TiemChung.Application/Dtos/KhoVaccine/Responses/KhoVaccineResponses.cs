namespace TiemChung.Application.Dtos.KhoVaccine.Responses;

public record LoVaccineResponse(
    Guid MaLo, Guid MaVaccine, string TenVaccine, Guid MaCoSo, string TenCoSo, string SoLo, DateOnly? NgaySanXuat,
    DateOnly HanSuDung, DateOnly NgayNhap, string NguonCap, int SoLuongNhap, int SoLuongTon, string? QuyCachDongGoi,
    int SoLieuMoiLo, bool DaHetHan, bool SapHetHan, bool DaDung);

/// <summary>Tổng tồn còn hạn của một vaccine tại một cơ sở.</summary>
public record TonKhoThapResponse(Guid MaVaccine, string TenVaccine, Guid MaCoSo, string TenCoSo, int SoLuongTon);

public record CanhBaoKhoResponse(
    int SoLoSapHetHan, int SoLoDaHetHan, int SoLoHetHang, List<TonKhoThapResponse> DsTonThap, List<LoVaccineResponse> DsLoCanXuLy);
