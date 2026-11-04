namespace TiemChung.Application.Dtos.DanhMuc.Responses;

/// <summary>SoVaccine: số vaccine đang tham chiếu – khác 0 thì không xóa được.</summary>
public record HangSanXuatResponse(Guid MaHang, string TenHang, string? QuocGia, int SoVaccine);

public record NhomBenhResponse(Guid MaNhomBenh, string TenNhomBenh, string? MoTa, int SoVaccine);

public record ChuongTrinhResponse(
    Guid MaChuongTrinh, string TenChuongTrinh, string LoaiChuongTrinh, bool MienPhi, int? DoTuoiTuThang,
    int? DoTuoiDenThang, string? MoTa);

public record CoSoResponse(
    Guid MaCoSo, string TenCoSo, string DiaChi, string QuanHuyen, string? SoDienThoai, string? GioLamViec, bool TrangThai);

public record KhungGioResponse(
    Guid MaKhungGio, Guid MaCoSo, DateOnly Ngay, TimeOnly GioBatDau, TimeOnly GioKetThuc, int SoLuongToiDa, int SoLuongDaDat);

public record SinhKhungGioResponse(int SoDaTao, int SoBoQua);
