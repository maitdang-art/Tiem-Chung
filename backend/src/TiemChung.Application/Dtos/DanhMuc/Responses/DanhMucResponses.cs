namespace TiemChung.Application.Dtos.DanhMuc.Responses;

/// <summary>SoVaccine: số vaccine đang tham chiếu – khác 0 thì không xóa được.</summary>
public record HangSanXuatResponse(string MaHang, string TenHang, string? QuocGia, int SoVaccine);

public record NhomBenhResponse(string MaNhomBenh, string TenNhomBenh, string? MoTa, int SoVaccine);

public record ChuongTrinhResponse(
    string MaChuongTrinh, string TenChuongTrinh, string LoaiChuongTrinh, bool MienPhi, int? DoTuoiTuThang,
    int? DoTuoiDenThang, string? MoTa);

public record CoSoResponse(
    string MaCoSo, string TenCoSo, string DiaChi, string MaPhuongXa, string TenPhuongXa, string? SoDienThoai, string? GioLamViec, bool TrangThai);

public record KhungGioResponse(
    string MaKhungGio, string MaCoSo, DateOnly Ngay, TimeOnly GioBatDau, TimeOnly GioKetThuc, int SoLuongToiDa, int SoLuongDaDat);

public record SinhKhungGioResponse(int SoDaTao, int SoBoQua);
