namespace TiemChung.Domain.Constants;

// Hằng của module Đặt lịch tiêm dịch vụ & Thanh toán trực tuyến (bổ sung cho HangSo.cs).

public static class QuyDinhDatLich
{
    /// <summary>Số ngày mặc định / tối đa khi người dân xem khung giờ trống của một cơ sở.</summary>
    public const int SoNgayXemKhungGioMacDinh = 14;
    public const int SoNgayXemKhungGioToiDa = 60;

    /// <summary>Phiếu còn hủy được (người dân trước ngày hẹn / lễ tân): chưa đến cơ sở.</summary>
    public static readonly string[] PhieuDuocHuy = [TrangThaiPhieu.DaDatLich];

    /// <summary>Phiếu dịch vụ người dân còn tự đổi khung giờ hẹn được (chưa đến cơ sở, trước ngày hẹn).</summary>
    public static readonly string[] PhieuDuocDoiLich = [TrangThaiPhieu.DaDatLich];

    /// <summary>Phiếu dịch vụ còn được thanh toán trực tuyến: từ lúc đặt lịch đến trước khi tiêm.</summary>
    public static readonly string[] PhieuDuocThanhToanOnline = [TrangThaiPhieu.DaDatLich, TrangThaiPhieu.ChoKham, TrangThaiPhieu.ChoTiem];

    /// <summary>Phiếu đang chờ tiêm: vaccine trong phiếu này không được đặt thêm cho cùng hồ sơ.</summary>
    public static readonly string[] PhieuDangMo = [TrangThaiPhieu.DaDatLich, TrangThaiPhieu.ChoKham, TrangThaiPhieu.ChoTiem];

    /// <summary>Mũi trong phiếu còn đang chờ tiêm.</summary>
    public static readonly string[] ChiTietDangCho = [TrangThaiChiTiet.ChoTiem, TrangThaiChiTiet.DuocChiDinh];
}
