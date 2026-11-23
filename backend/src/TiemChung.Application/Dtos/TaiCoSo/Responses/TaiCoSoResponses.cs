using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Dtos.TaiCoSo.Responses;

/// <summary>Một mũi trong phiếu đăng ký.</summary>
public record ChiTietPhieuResponse(string MaChiTiet, string MaVaccine, string TenVaccine, int MuiThu, decimal DonGia, string TrangThai);

/// <summary>Phiếu đăng ký trong hàng chờ của nhân viên (tiếp nhận, khám, tiêm).</summary>
/// <param name="LoaiPhieu">DICH_VU (theo khung giờ) hoặc TCMR (theo đợt tiêm).</param>
/// <param name="NgayHen">Ngày hẹn (dịch vụ) hoặc ngày bắt đầu đợt (TCMR).</param>
/// <param name="NgayHenDen">Bằng NgayHen với phiếu dịch vụ; ngày kết thúc đợt với phiếu TCMR.</param>
/// <param name="SoTienPhaiTra">Tổng đơn giá các mũi còn tính tiền (không tính mũi tạm hoãn/chống chỉ định/hủy).</param>
public record PhieuTaiCoSoResponse(
    string MaPhieu, string SoDon, string LoaiPhieu,
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string GioiTinh,
    string TenNguoiDat, string SdtNguoiDat,
    DateOnly NgayHen, DateOnly NgayHenDen, TimeOnly GioBatDau, TimeOnly GioKetThuc, string? TenDot,
    decimal TongTien, decimal SoTienPhaiTra, string TrangThai, string TrangThaiThanhToan, string? LyDo, bool CoHoaDon,
    DateTime NgayCapNhat, List<ChiTietPhieuResponse> ChiTiet);

/// <summary>Kết quả Rule Engine cho một mũi đang chờ bác sĩ chỉ định.</summary>
public record KiemTraMuiResponse(string MaChiTiet, string? ChongChiDinhVaccine, KiemTraTiemResponse KetQua);

/// <summary>Thông tin bác sĩ cần khi khám sàng lọc một phiếu.</summary>
public record PhieuKhamResponse(
    PhieuTaiCoSoResponse Phieu, HoSoResponse HoSo, List<MuiDaTiemResponse> SoTiem, List<KiemTraMuiResponse> KiemTra);

public record KhamSangLocTomTatResponse(
    string TenBacSi, decimal? CanNang, decimal NhietDo, string? HuyetAp, int? NhipTim, string? KetQuaKham, string KetLuan,
    DateTime ThoiGianKham);

public record LoVaccineResponse(string MaLo, string SoLo, DateOnly HanSuDung, int SoLuongTon, string NguonCap);

/// <summary>Các lô dùng được cho một mũi, sắp theo hạn dùng (hết hạn trước dùng trước) – phần tử đầu là lô gợi ý.</summary>
/// <param name="DuongDung">Đường dùng của vaccine – vị trí tiêm phải khớp (UONG chỉ chọn "Uống").</param>
/// <param name="LieuLuong">Thể tích một liều (ml).</param>
public record LoChoMuiResponse(string MaChiTiet, List<LoVaccineResponse> LoKhaDung, string DuongDung = "", decimal LieuLuong = 0);

/// <summary>Thông tin điều dưỡng cần khi tiêm một phiếu.</summary>
/// <param name="DuocTiem">false khi phiếu dịch vụ chưa thanh toán.</param>
public record PhieuTiemResponse(
    PhieuTaiCoSoResponse Phieu, string? TienSuBenh, string? DiUng, KhamSangLocTomTatResponse? Kham, bool DuocTiem,
    List<LoChoMuiResponse> Lo);

/// <summary>Một người đang được theo dõi sau tiêm.</summary>
public record TheoDoiResponse(
    string MaTheoDoi, string MaLichSu, string MaPhieu, string SoDon, string HoTen, DateOnly NgaySinh, string TenVaccine, int MuiThu,
    string? SoLo, string? ViTriTiem, DateTime ThoiGianBatDau, DateTime ThoiGianDuKienKetThuc, string TenNguoiTheoDoi);

public record HoaDonResponse(
    string MaHoaDon, string SoHoaDon, DateTime NgayLap, string TenNguoiLap,
    string SoDon, string TenCoSo, string DiaChiCoSo, string? SdtCoSo,
    string TenKhachHang, string SdtKhachHang, string TenNguoiTiem,
    List<ChiTietPhieuResponse> ChiTiet,
    decimal TongTienTruocThue, decimal ThueSuat, decimal TienThue, decimal TongThanhToan, string? PhuongThucThanhToan);

/// <summary>Kết quả tra cứu hồ sơ của nhân viên.</summary>
/// <param name="TenLienHe">Chủ tài khoản, hoặc người liên hệ lễ tân ghi khi hồ sơ chưa có tài khoản.</param>
/// <param name="CoTaiKhoan">false = hồ sơ đăng ký tại quầy, chưa được liên kết vào tài khoản.</param>
public record HoSoTraCuuResponse(
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string GioiTinh, string QuanHe, string? SoDinhDanh,
    string? TenLienHe, string? SdtLienHe, bool CoTaiKhoan);

/// <summary>Kết quả đăng ký tại quầy. MaLienKet: in cho khách để sau này liên kết hồ sơ vào tài khoản (trống nếu hồ sơ đã có tài khoản).</summary>
public record DangKyTaiQuayResponse(string MaPhieu, string SoDon, decimal TongTien, string? MaLienKet);

/// <summary>Khung giờ hôm nay của cơ sở – lễ tân chọn khi đăng ký tại quầy.</summary>
public record KhungGioHomNayResponse(string MaKhungGio, TimeOnly GioBatDau, TimeOnly GioKetThuc, int ConLai);
