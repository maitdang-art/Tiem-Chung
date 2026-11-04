namespace TiemChung.Domain.Constants;

// Hằng của module Đặt lịch tiêm dịch vụ & Thanh toán trực tuyến (bổ sung cho HangSo.cs).

public static class QuyDinhDatLich
{
    /// <summary>Tiền tố số đơn của phiếu đăng ký: TC20261105-001234.</summary>
    public const string TienToSoDon = "TC";

    /// <summary>Số ngày mặc định / tối đa khi người dân xem khung giờ trống của một cơ sở.</summary>
    public const int SoNgayXemKhungGioMacDinh = 14;
    public const int SoNgayXemKhungGioToiDa = 60;

    /// <summary>Phiếu người dân còn tự hủy được (chưa check-in tại cơ sở).</summary>
    public static readonly string[] PhieuDuocHuy = [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.YeuCauBoSung, TrangThaiPhieu.DaDuyet];

    /// <summary>Phiếu dịch vụ người dân còn tự đổi khung giờ hẹn được (chưa được duyệt).</summary>
    public static readonly string[] PhieuDuocDoiLich = [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.YeuCauBoSung];

    /// <summary>Phiếu dịch vụ còn được thanh toán trực tuyến.</summary>
    public static readonly string[] PhieuDuocThanhToanOnline = [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.DaDuyet];

    /// <summary>Phiếu đang chờ tiêm: vaccine trong phiếu này không được đặt thêm cho cùng hồ sơ.</summary>
    public static readonly string[] PhieuDangMo =
        [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.YeuCauBoSung, TrangThaiPhieu.DaDuyet, TrangThaiPhieu.ChoKham, TrangThaiPhieu.ChoTiem];

    /// <summary>Mũi trong phiếu còn đang chờ tiêm.</summary>
    public static readonly string[] ChiTietDangCho = [TrangThaiChiTiet.ChoTiem, TrangThaiChiTiet.DuocChiDinh];
}
