using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Dtos.DatLich.Responses;

/// <summary>Giỏ tiêm của một hồ sơ.</summary>
public record GioTiemHoSoResponse(
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string QuanHe, decimal TongTien,
    List<GioTiemVaccineResponse> DsVaccine);

/// <summary>Một vaccine trong giỏ kèm kết quả Rule Engine nếu tiêm từ hôm nay (mũi thứ mấy, ngày sớm nhất, lý do).</summary>
public record GioTiemVaccineResponse(
    string MaVaccine, string TenVaccine, string? HinhAnh, decimal Gia, DateTime NgayThem, KiemTraTiemResponse DieuKien);

/// <summary>Cơ sở còn khung giờ trống để đặt lịch.</summary>
public record CoSoDatLichResponse(
    string MaCoSo, string TenCoSo, string DiaChi, string MaPhuongXa, string TenPhuongXa, string? SoDienThoai, string? GioLamViec,
    DateOnly NgayTrongGanNhat);

public record KhungGioTrongResponse(
    string MaKhungGio, DateOnly Ngay, TimeOnly GioBatDau, TimeOnly GioKetThuc, int SoLuongToiDa, int SoLuongDaDat, int ConLai);

public record DatLichResponse(string MaPhieu, string SoDon, decimal TongTien);
