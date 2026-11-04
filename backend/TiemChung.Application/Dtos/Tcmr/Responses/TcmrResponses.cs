namespace TiemChung.Application.Dtos.Tcmr.Responses;

// ---------------- Chương trình & lịch TCMR quốc gia ----------------

public record ChuongTrinhResponse(
    Guid MaChuongTrinh, string TenChuongTrinh, string LoaiChuongTrinh, bool MienPhi, int? DoTuoiTuThang, int? DoTuoiDenThang,
    string? CoQuanBanHanh, string? MoTa, bool TrangThai, int SoVaccine, int SoMuiTrongLich);

/// <summary>Vắc xin thuộc chương trình TCMR – lựa chọn khi lập lịch và tạo đợt.</summary>
public record VaccineTcmrResponse(Guid MaVaccine, string TenVaccine, int? DoTuoiTu, int? DoTuoiDen, int SoMui, bool TrangThai);

public record LichTcmrResponse(Guid MaLichCt, Guid MaVaccine, string TenVaccine, int MuiThu, int DoTuoiThang, bool BatBuoc, string? GhiChu);

// ---------------- Đợt tiêm ----------------

public record CoSoLuaChonResponse(Guid MaCoSo, string TenCoSo, string DiaChi, string QuanHuyen);

public record DotVaccineResponse(Guid MaVaccine, string TenVaccine, int SoLuongCap);

public record DotTiemResponse(
    Guid MaDot, string TenDot, Guid MaCoSo, string TenCoSo, string DiaChiCoSo,
    DateOnly NgayBatDau, DateOnly NgayKetThuc, TimeOnly GioBatDau, TimeOnly GioKetThuc,
    int? DoTuoiTuThang, int? DoTuoiDenThang, int SoLuongToiDa, int SoDaDangKy, string TrangThai,
    List<DotVaccineResponse> Vaccine)
{
    /// <summary>Số chỗ còn lại = số lượng tối đa − số phiếu còn hiệu lực.</summary>
    public int ConLai => Math.Max(0, SoLuongToiDa - SoDaDangKy);
}

public record MuiDangKyResponse(Guid MaVaccine, string TenVaccine, int MuiThu, string TrangThai);

/// <summary>Một phiếu đăng ký trong danh sách đăng ký của đợt (quản trị).</summary>
public record DangKyDotResponse(
    Guid MaPhieu, string SoDon, Guid MaHoSo, string HoTen, DateOnly NgaySinh, string GioiTinh,
    string ChuTaiKhoan, string SoDienThoai, string TrangThai, string? LyDo, DateTime NgayTao, List<MuiDangKyResponse> Mui);

// ---------------- Điều kiện tham gia & mời tiêm (Rule Engine) ----------------

/// <summary>Mũi TCMR đến hạn/quá hạn mà hồ sơ tiêm được trong đợt.</summary>
public record MuiCoTheTiemResponse(Guid MaVaccine, string TenVaccine, int MuiThu, DateOnly NgayDuKien, string TrangThai);

public record UngVienMoiTiemResponse(
    Guid MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, Guid MaTaiKhoan, string ChuTaiKhoan, string SoDienThoai,
    List<MuiCoTheTiemResponse> Mui, bool DaMoi, bool DaDangKy)
{
    /// <summary>Tài khoản chưa được mời cho đợt này và hồ sơ chưa đăng ký.</summary>
    public bool SeMoi => !DaMoi && !DaDangKy;
}

public record XemTruocMoiTiemResponse(int SoTaiKhoanSeMoi, List<UngVienMoiTiemResponse> DanhSach);

// ---------------- Người dân ----------------

public record PhieuTrongDotResponse(Guid MaPhieu, string SoDon, string TrangThai, DateTime NgayTao, bool DuocHuy, List<MuiDangKyResponse> Mui);

/// <summary>Một hồ sơ của tài khoản đang đăng nhập, xét với một đợt tiêm.</summary>
public record HoSoTrongDotResponse(
    Guid MaHoSo, string HoTen, DateOnly NgaySinh, int TuoiThang, string QuanHe,
    List<MuiCoTheTiemResponse> MuiCoTheTiem, PhieuTrongDotResponse? PhieuDaDangKy, string? LyDoKhongDuDieuKien);

public record KetQuaDangKyTcmrResponse(Guid MaPhieu, string SoDon);
