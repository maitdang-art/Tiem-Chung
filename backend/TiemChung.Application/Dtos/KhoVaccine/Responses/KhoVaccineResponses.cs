
namespace TiemChung.Application.Dtos.KhoVaccine.Responses;

/// <param name="SoLuongNhap">Số liều đã nhập (cộng dồn các lần).</param>
/// <param name="SoLuongTon">Số liều còn lại = nhập − đã tiêm − đã hủy.</param>
public record LoVaccineResponse(
    string MaLo, string MaVaccine, string TenVaccine, string MaCoSo, string TenCoSo, string SoLo, DateOnly? NgaySanXuat,
    DateOnly HanSuDung, DateOnly NgayNhap, string NguonCap, int SoLuongNhap, int SoLuongTon, string DonViTinh,
    int SoLieuMoiDonVi, int SoLieuHuy, string? LyDoHuy, bool DaHetHan, bool SapHetHan, bool DaDung)
{
    /// <summary>Ví dụ "Lọ 10 liều", "Bơm tiêm 1 liều".</summary>
    public string QuyCach => $"{char.ToUpper(TiemChung.Domain.Constants.DonViTinh.Ten(DonViTinh)[0])}{TiemChung.Domain.Constants.DonViTinh.Ten(DonViTinh)[1..]} {SoLieuMoiDonVi} liều";
}

/// <summary>Thông tin một số lô đã có trong hệ thống – để điền sẵn ngày sản xuất / hạn dùng khi nhập lô.</summary>
/// <param name="MaLoTaiCoSo">Lô cùng số lô tại cơ sở đang nhập (nhập tiếp sẽ cộng dồn vào lô này).</param>
public record TraCuuSoLoResponse(
    DateOnly? NgaySanXuat, DateOnly HanSuDung, string DonViTinh, int SoLieuMoiDonVi, string? MaLoTaiCoSo, int? SoLuongTonTaiCoSo);

/// <summary>Tổng tồn còn hạn của một vaccine tại một cơ sở.</summary>
public record TonKhoThapResponse(string MaVaccine, string TenVaccine, string MaCoSo, string TenCoSo, int SoLuongTon);

public record CanhBaoKhoResponse(
    int SoLoSapHetHan, int SoLoDaHetHan, int SoLoHetHang, List<TonKhoThapResponse> DsTonThap, List<LoVaccineResponse> DsLoCanXuLy);
