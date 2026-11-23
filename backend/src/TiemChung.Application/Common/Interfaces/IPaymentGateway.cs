namespace TiemChung.Application.Common.Interfaces;

/// <summary>Thông tin gửi sang cổng thanh toán để tạo giao dịch.</summary>
/// <param name="MaThamChieu">Mã giao dịch phía hệ thống (mã thanh toán) – cổng trả lại nguyên vẹn khi báo kết quả.</param>
public record YeuCauThanhToanOnline(string MaThamChieu, decimal SoTien, string NoiDung, string DiaChiIp);

/// <summary>Kết quả cổng thanh toán báo về (qua return URL hoặc IPN).</summary>
/// <param name="ChuKyHopLe">false = dữ liệu bị sửa hoặc không phải do cổng gửi; các trường còn lại không đáng tin.</param>
/// <param name="MaGiaoDich">Mã giao dịch phía cổng thanh toán.</param>
public record KetQuaCongThanhToan(bool ChuKyHopLe, string? MaThamChieu, decimal SoTien, bool ThanhCong, string? MaGiaoDich);

/// <summary>
/// Cổng thanh toán trực tuyến (VNPay). Khi chưa cấu hình khóa VNPay, hệ thống dùng cổng giả lập
/// để chạy thử toàn bộ luồng ở máy phát triển.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>Tên hiển thị của cổng, ví dụ "VNPay".</summary>
    string TenCong { get; }

    /// <summary>URL chuyển người dùng sang trang thanh toán.</summary>
    string TaoUrlThanhToan(YeuCauThanhToanOnline yeuCau);

    /// <summary>Kiểm tra chữ ký và đọc kết quả từ tham số cổng gửi về.</summary>
    KetQuaCongThanhToan DocKetQua(IReadOnlyDictionary<string, string> thamSo);
}
