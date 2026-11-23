namespace TiemChung.Application.Dtos.DatLich.Responses;

/// <summary>
/// Lịch hẹn của phiếu: phiếu dịch vụ theo khung giờ (TuNgay = DenNgay), phiếu TCMR theo đợt tiêm (có thể nhiều ngày).
/// </summary>
public record LichHenResponse(
    DateOnly TuNgay, DateOnly DenNgay, TimeOnly GioBatDau, TimeOnly GioKetThuc, string? MaKhungGio, string? MaDot, string? TenDot);

public record PhieuTomTatResponse(
    string MaPhieu, string SoDon, string MaHoSo, string HoTenNguoiTiem, string TenCoSo, LichHenResponse LichHen,
    List<string> DsTenVaccine, decimal TongTien, string TrangThai, string TrangThaiThanhToan, DateTime NgayTao);

public record PhieuChiTietResponse(
    string MaPhieu, string SoDon, NguoiTiemResponse NguoiTiem, CoSoTomTatResponse CoSo, LichHenResponse LichHen,
    decimal TongTien, string TrangThai, string TrangThaiThanhToan, string? LyDo, DateTime NgayTao, DateTime NgayCapNhat,
    List<ChiTietPhieuResponse> DsChiTiet, List<ThanhToanResponse> DsThanhToan, KhamSangLocTomTatResponse? KhamSangLoc)
{
    /// <summary>Người dân còn tự hủy được phiếu.</summary>
    public bool DuocHuy { get; init; }

    /// <summary>Người dân còn tự đổi khung giờ hẹn được (phiếu dịch vụ chưa duyệt / được yêu cầu bổ sung).</summary>
    public bool DuocDoiLich { get; init; }

    /// <summary>Còn thanh toán trực tuyến được.</summary>
    public bool DuocThanhToan { get; init; }
}

public record NguoiTiemResponse(string MaHoSo, string HoTen, DateOnly NgaySinh, string GioiTinh);

public record CoSoTomTatResponse(string MaCoSo, string TenCoSo, string DiaChi, string? SoDienThoai);

public record ChiTietPhieuResponse(string MaChiTiet, string MaVaccine, string TenVaccine, int MuiThu, decimal DonGia, string TrangThai);

public record ThanhToanResponse(
    string MaThanhToan, string PhuongThuc, decimal SoTien, string? MaGiaoDich, string TrangThai, decimal? SoTienHoan,
    DateTime NgayThanhToan);

/// <summary>Kết quả khám sàng lọc gần nhất của phiếu.</summary>
public record KhamSangLocTomTatResponse(
    DateTime ThoiGianKham, string TenBacSi, decimal NhietDo, decimal? CanNang, string? HuyetAp, int? NhipTim,
    string? KetQuaKham, string KetLuan);
