using TiemChung.Application.Dtos.PhuongXa;

namespace TiemChung.Application.Dtos.Tcmr.Responses;

// ---------------- Chương trình & lịch TCMR quốc gia ----------------

public record ChuongTrinhResponse(
    string MaChuongTrinh, string TenChuongTrinh, string LoaiChuongTrinh, bool MienPhi, int? DoTuoiTuThang, int? DoTuoiDenThang,
    string? CoQuanBanHanh, string? MoTa, bool TrangThai, int SoVaccine, int SoMuiTrongLich);

/// <summary>Vắc xin thuộc chương trình TCMR – lựa chọn khi lập lịch và tạo đợt.</summary>
public record VaccineTcmrResponse(string MaVaccine, string TenVaccine, int? DoTuoiTu, int? DoTuoiDen, int SoMui, bool TrangThai);

public record LichTcmrResponse(string MaLichCt, string MaVaccine, string TenVaccine, int MuiThu, int DoTuoiThang, bool BatBuoc, string? GhiChu);

// ---------------- Đợt tiêm ----------------

public record CoSoLuaChonResponse(string MaCoSo, string TenCoSo, string DiaChi, string MaPhuongXa, string TenPhuongXa);

public record DotVaccineResponse(string MaVaccine, string TenVaccine, int SoLuongCap);

public record DotTiemResponse(
    string MaDot, string TenDot, string MaCoSo, string TenCoSo, string DiaChiCoSo,
    DateOnly NgayBatDau, DateOnly NgayKetThuc, TimeOnly GioBatDau, TimeOnly GioKetThuc,
    int? DoTuoiTuThang, int? DoTuoiDenThang, int SoLuongToiDa, int SoDaDangKy, string TrangThai,
    List<DotVaccineResponse> Vaccine,
    // Phạm vi địa bàn mời tiêm; rỗng = toàn thành phố
    List<PhuongXaResponse> PhamVi)
{
    /// <summary>Số chỗ còn lại = số lượng tối đa − số phiếu còn hiệu lực.</summary>
    public int ConLai => Math.Max(0, SoLuongToiDa - SoDaDangKy);
}

public record MuiDangKyResponse(string MaVaccine, string TenVaccine, int MuiThu, string TrangThai);

/// <summary>Một phiếu đăng ký trong danh sách đăng ký của đợt (quản trị).</summary>
public record DangKyDotResponse(
    string MaPhieu, string SoDon, string MaHoSo, string HoTen, DateOnly NgaySinh, string GioiTinh,
    string ChuTaiKhoan, string SoDienThoai, string TrangThai, string? LyDo, DateTime NgayTao, List<MuiDangKyResponse> Mui);

// ---------------- Điều kiện tham gia & mời tiêm (Rule Engine) ----------------

/// <summary>Mũi TCMR đến hạn/quá hạn mà hồ sơ tiêm được trong đợt.</summary>
public record MuiCoTheTiemResponse(string MaVaccine, string TenVaccine, int MuiThu, DateOnly NgayDuKien, string TrangThai);

/// <summary>
/// Hồ sơ thuộc đối tượng mời của đợt. Kênh TAI_KHOAN: gửi thông báo + email vào tài khoản quản lý hồ sơ;
/// kênh LIEN_HE: hồ sơ chưa có tài khoản (tạo tại quầy) – cán bộ trạm gọi điện cho người liên hệ.
/// </summary>
public record UngVienMoiTiemResponse(
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string Kenh, string? MaTaiKhoan, string ChuTaiKhoan,
    string SoDienThoai, string? TenPhuongXa, List<MuiCoTheTiemResponse> Mui, bool DaMoi, bool DaDangKy)
{
    /// <summary>Chưa được mời cho đợt này và chưa đăng ký.</summary>
    public bool SeMoi => !DaMoi && !DaDangKy;
}

/// <param name="SoHoSoChuaKhaiPhuongXa">Hồ sơ trong độ tuổi của đợt nhưng chưa khai phường/xã nên không xét mời (đợt có phạm vi địa bàn).</param>
public record XemTruocMoiTiemResponse(
    int SoTaiKhoanSeMoi, int SoHoSoSeLienHe, int SoHoSoChuaKhaiPhuongXa, List<PhuongXaResponse> PhamVi,
    List<UngVienMoiTiemResponse> DanhSach);

public record KetQuaMoiTiemResponse(int SoTaiKhoan, int SoHoSoCanLienHe)
{
    public int Tong => SoTaiKhoan + SoHoSoCanLienHe;
}

/// <summary>Đợt đang mở kèm tình hình mời – màn "Mời tiêm chủng mở rộng" của lễ tân trạm.</summary>
public record DotMoiTiemResponse(
    string MaDot, string TenDot, string MaCoSo, string TenCoSo, DateOnly NgayBatDau, DateOnly NgayKetThuc, string TrangThai,
    int SoDaDangKy, int SoLuongToiDa, int SoDaMoiTaiKhoan, int SoCanLienHe, int SoChoLienHe, List<PhuongXaResponse> PhamVi);

/// <summary>Một hồ sơ chưa có tài khoản cần liên hệ mời tiêm (gọi điện / gửi giấy mời).</summary>
public record LienHeMoiTiemResponse(
    string MaMoiTiem, string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string GioiTinh,
    string? HoTenNguoiLienHe, string? SdtNguoiLienHe, string? DiaChi, string? TenPhuongXa,
    List<MuiCoTheTiemResponse> Mui, string TrangThai, string? GhiChu, DateTime ThoiGian, string? NguoiCapNhat, bool TuDong,
    bool DaDangKy);

// ---------------- Người dân ----------------

public record PhieuTrongDotResponse(string MaPhieu, string SoDon, string TrangThai, DateTime NgayTao, bool DuocHuy, List<MuiDangKyResponse> Mui);

/// <summary>Một hồ sơ của tài khoản đang đăng nhập, xét với một đợt tiêm.</summary>
public record HoSoTrongDotResponse(
    string MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string QuanHe,
    List<MuiCoTheTiemResponse> MuiCoTheTiem, PhieuTrongDotResponse? PhieuDaDangKy, string? LyDoKhongDuDieuKien);

public record KetQuaDangKyTcmrResponse(string MaPhieu, string SoDon);
